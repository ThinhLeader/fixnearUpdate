package com.example.fixnear.features.customer.shop

import android.content.Intent
import android.os.Bundle
import android.view.View
import androidx.appcompat.app.AppCompatActivity
import androidx.lifecycle.lifecycleScope
import androidx.recyclerview.widget.LinearLayoutManager
import com.bumptech.glide.Glide
import com.example.fixnear.R
import com.example.fixnear.core.network.RetrofitClient
import com.example.fixnear.data.dto.shop.ShopPublicServiceItem
import com.example.fixnear.databinding.ActivityShopDetailBinding
import com.example.fixnear.features.customer.billing.*
import com.example.fixnear.features.customer.catalog.*
import com.example.fixnear.features.customer.chat.*
import com.example.fixnear.features.customer.discovery.*
import com.example.fixnear.features.customer.home.*
import com.example.fixnear.features.customer.notification.*
import com.example.fixnear.features.customer.quote.*
import com.example.fixnear.features.customer.repair.*
import com.example.fixnear.features.customer.review.*
import com.example.fixnear.features.customer.schedule.*
import com.example.fixnear.features.shared.chat.*
import java.util.Locale
import kotlinx.coroutines.launch

class ShopDetailActivity : AppCompatActivity() {

    private lateinit var binding: ActivityShopDetailBinding
    private lateinit var serviceAdapter: ShopServiceCardAdapter

    private var shopId = -1
    private var selectedServiceId: Int? = null
    private var selectedServiceName: String? = null
    private var page = 0
    private var totalPages = 1
    private var loading = false

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        binding = ActivityShopDetailBinding.inflate(layoutInflater)
        setContentView(binding.root)

        shopId = intent.getIntExtra("SHOP_ID", -1)
        selectedServiceId = intent.getIntExtra("SERVICE_ID", -1).takeIf { it > 0 }
        selectedServiceName = intent.getStringExtra("SERVICE_NAME")

        setupViews()

        if (shopId <= 0) {
            binding.tvStatus.text = "Cửa hàng không hợp lệ."
            binding.progress.visibility = View.GONE
            return
        }

        loadProfile()
        loadServices(1)
    }

    private fun setupViews() {
        binding.btnBack.setOnClickListener { finish() }
        binding.btnMoreServices.setOnClickListener { loadServices(page + 1) }
        binding.btnShopReviews.setOnClickListener {
            startActivity(
                Intent(this, ShopReviewsActivity::class.java).apply {
                    putExtra("SHOP_ID", shopId)
                    putExtra("SHOP_NAME", binding.tvName.text.toString())
                }
            )
        }

        serviceAdapter = ShopServiceCardAdapter { service -> onServiceSelected(service) }

        binding.rvServices.apply {
            layoutManager = LinearLayoutManager(this@ShopDetailActivity)
            adapter = serviceAdapter
            isNestedScrollingEnabled = false
        }

        binding.btnBooking.setOnClickListener {
            val service = serviceAdapter.getSelectedItem()
            if (service == null) {
                binding.tvStatus.text = "Hãy chọn một dịch vụ trước khi tạo yêu cầu sửa chữa."
                return@setOnClickListener
            }
            startActivity(
                Intent(this, CreateRepairRequestActivity::class.java).apply {
                    putExtra("SHOP_ID", shopId)
                    putExtra("SHOP_NAME", binding.tvName.text.toString())
                    putExtra("SERVICE_ID", service.serviceId)
                    putExtra("SERVICE_NAME", service.serviceName)
                }
            )
        }
        updateBookingState()
    }

    private fun onServiceSelected(service: ShopPublicServiceItem) {
        selectedServiceId = service.serviceId
        selectedServiceName = service.serviceName
        binding.tvSelectedService.text = "Dịch vụ đã chọn: ${service.serviceName}"
        updateBookingState()
    }

    private fun updateBookingState() {
        // Chỉ chấp nhận dịch vụ có thật trong danh sách Shop trả về, không tin mỗi Intent.
        val selected = serviceAdapter.getSelectedItem()
        val ready = selected != null
        binding.btnBooking.isEnabled = ready
        binding.btnBooking.alpha = if (ready) 1f else 0.55f
        binding.tvSelectedService.visibility = if (ready) View.VISIBLE else View.GONE
        binding.tvSelectedService.text = if (ready) {
            "Dịch vụ đã chọn: ${selected?.serviceName.orEmpty()}"
        } else {
            ""
        }
    }

    private fun loadProfile() =
        lifecycleScope.launch {
            try {
                val response = RetrofitClient.shopPublicApi.getProfile(shopId)
                if (!response.isSuccessful) {
                    binding.tvStatus.text =
                        "Không tải được thông tin cửa hàng. Vui lòng thử lại."
                    return@launch
                }
                val shop = response.body()?.data ?: return@launch
                binding.tvName.text = shop.shopName
                binding.tvRating.text = buildString {
                    append(String.format(Locale("vi", "VN"), "★ %.1f", shop.ratingAverage))
                    if (shop.isVerified) append("  • Đã xác minh")
                }
                binding.tvAddress.text =
                    listOfNotNull(
                            shop.address?.addressLine,
                            shop.address?.wardName,
                            shop.address?.provinceName,
                        )
                        .filter { it.isNotBlank() }
                        .joinToString(", ")
                binding.tvContact.text =
                    listOfNotNull(shop.phone, shop.email)
                        .filter { it.isNotBlank() }
                        .joinToString(" • ")
                binding.tvDescription.text =
                    shop.description?.takeIf { it.isNotBlank() } ?: "Cửa hàng chưa cập nhật mô tả."

                val primaryImage =
                    shop.images.firstOrNull { it.isPrimary }?.imageUrl
                        ?: shop.images.firstOrNull()?.imageUrl
                val displayImage = primaryImage ?: shop.logoUrl

                if (!displayImage.isNullOrBlank()) {
                    Glide.with(this@ShopDetailActivity)
                        .load(displayImage)
                        .centerCrop()
                        .placeholder(R.drawable.logo_fixnear)
                        .error(R.drawable.logo_fixnear)
                        .into(binding.imgCover)

                    Glide.with(this@ShopDetailActivity)
                        .load(shop.logoUrl ?: displayImage)
                        .centerCrop()
                        .placeholder(R.drawable.logo_fixnear)
                        .error(R.drawable.logo_fixnear)
                        .into(binding.imgAvatar)
                } else {
                    binding.imgCover.setImageResource(R.drawable.logo_fixnear)
                    binding.imgAvatar.setImageResource(R.drawable.logo_fixnear)
                }
            } catch (e: Exception) {
                binding.tvStatus.text = "Không thể tải thông tin cửa hàng. Vui lòng kiểm tra kết nối."
            }
        }

    private fun loadServices(nextPage: Int) {
        if (loading || nextPage > totalPages) return
        loading = true
        binding.progress.visibility = View.VISIBLE
        binding.btnMoreServices.visibility = View.GONE

        lifecycleScope.launch {
            try {
                // Load all pages so the selected service is available beyond the first ten.
                val response = RetrofitClient.shopPublicApi.getServices(shopId, nextPage, 50)
                if (!response.isSuccessful) {
                    binding.tvStatus.text = "Không tải được danh sách dịch vụ. Vui lòng thử lại."
                    return@launch
                }
                val body = response.body() ?: return@launch
                page = body.page
                totalPages = body.totalPages
                val all = body.data.toMutableList()
                var next = body.page + 1
                while (next <= body.totalPages) {
                    val more = RetrofitClient.shopPublicApi.getServices(shopId, next, 50)
                    if (!more.isSuccessful)
                        throw java.io.IOException("Không tải đủ dịch vụ. Vui lòng thử lại.")
                    val data = more.body() ?: throw java.io.IOException("Dữ liệu dịch vụ trống")
                    all.addAll(data.data)
                    page = next++
                }
                val available = all.distinctBy { it.serviceId }
                val incomingId = selectedServiceId
                val incomingName = selectedServiceName.orEmpty().trim()

                if (incomingId != null) {
                    // Khi khách đi từ "Tìm dịch vụ", chỉ hiển thị đúng thẻ
                    // có serviceId được chọn. Không đưa các dịch vụ khác
                    // (ví dụ Thay màn hình) vào RecyclerView.
                    val byId = available.firstOrNull { it.serviceId == incomingId }
                    val validService = byId?.takeIf { item ->
                        incomingName.isBlank() || item.serviceName.trim()
                            .equals(incomingName, ignoreCase = true)
                    }

                    serviceAdapter.submitItems(
                        validService?.let { listOf(it) }.orEmpty(),
                        append = false,
                    )
                    serviceAdapter.setSelectedService(validService?.serviceId)
                    selectedServiceId = validService?.serviceId
                    selectedServiceName = validService?.serviceName

                    binding.tvStatus.text = when {
                        validService != null ->
                            "Đây là dịch vụ bạn đã chọn tại cửa hàng."
                        byId != null ->
                            "Thông tin dịch vụ chưa khớp. Vui lòng quay lại tìm kiếm " +
                                "và chọn lại dịch vụ."
                        else ->
                            "Cửa hàng hiện chưa cung cấp dịch vụ bạn chọn. " +
                                "Vui lòng quay lại tìm cửa hàng khác hoặc liên hệ cửa hàng."
                    }
                } else {
                    // Vào thẳng trang cửa hàng: người dùng tự chọn trong
                    // toàn bộ dịch vụ đang hoạt động của Shop.
                    serviceAdapter.submitItems(available, append = false)
                    serviceAdapter.setSelectedService(null)
                    selectedServiceName = null
                    binding.tvStatus.text = if (available.isEmpty()) {
                        "Cửa hàng chưa có dịch vụ đang hoạt động."
                    } else {
                        "Chạm vào một dịch vụ để tạo yêu cầu sửa chữa."
                    }
                }

                // Nút đặt lịch và nhãn "Đã chọn" chỉ dựa vào thẻ thật
                // do API Shop trả về, không dựa vào tên trong Intent.
                updateBookingState()
            } catch (e: Exception) {
                binding.tvStatus.text = "Không thể kết nối đến cửa hàng. Vui lòng thử lại."
            } finally {
                loading = false
                binding.progress.visibility = View.GONE
                binding.btnMoreServices.visibility =
                    if (page < totalPages) View.VISIBLE else View.GONE
            }
        }
    }
}
