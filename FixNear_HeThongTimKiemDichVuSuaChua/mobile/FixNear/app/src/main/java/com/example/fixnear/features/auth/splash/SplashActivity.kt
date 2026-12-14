package com.example.fixnear.features.auth.splash

import android.content.Intent
import android.os.Bundle
import androidx.core.splashscreen.SplashScreen.Companion.installSplashScreen
import androidx.lifecycle.lifecycleScope
import com.example.fixnear.core.network.*
import com.example.fixnear.core.session.*
import kotlinx.coroutines.launch

/** Khôi phục phiên hợp lệ, không buộc đăng nhập lại sau mỗi lần mở ứng dụng. */
class SplashActivity : androidx.appcompat.app.AppCompatActivity() {
    private var checking = false

    override fun onCreate(savedInstanceState: Bundle?) {
        installSplashScreen()
        super.onCreate(savedInstanceState)
        setContentView(com.example.fixnear.R.layout.activity_splash)
        findViewById<android.view.View>(com.example.fixnear.R.id.splashRetry).setOnClickListener {
            route()
        }
        findViewById<android.view.View>(com.example.fixnear.R.id.splashLogin).setOnClickListener {
            login()
        }
        route()
    }

    private fun login() {
        startActivity(
            Intent(this, com.example.fixnear.features.auth.login.LoginActivity::class.java)
        )
        finish()
    }

    private fun route() {
        if (checking) return
        val session = SessionManager(this)
        if (!session.isLoggedIn()) {
            login()
            return
        }
        checking = true
        findViewById<android.view.View>(com.example.fixnear.R.id.splashLoading).visibility =
            android.view.View.VISIBLE
        lifecycleScope.launch {
            try {
                when (val result = apiRequest { RetrofitClient.profileApi.me() }) {
                    is ApiResult.Success -> {
                        val p = result.data
                        val destination = ActorDestination.home(p.roleType, p.isPartner)
                        if (
                            p.userId != session.getUserId() ||
                                p.roleType != session.getRoleType() ||
                                destination == null
                        ) {
                            session.clearSession()
                            login()
                            return@launch
                        }
                        session.updateFullName(p.fullName)
                        startActivity(
                            Intent(this@SplashActivity, destination)
                                .addFlags(
                                    Intent.FLAG_ACTIVITY_CLEAR_TOP or
                                        Intent.FLAG_ACTIVITY_SINGLE_TOP
                                )
                        )
                        finish()
                    }
                    is ApiResult.Failure ->
                        if (result.statusCode in listOf(401, 403, 404)) {
                            session.clearSession()
                            login()
                        } else {
                            findViewById<android.widget.TextView>(
                                    com.example.fixnear.R.id.splashState
                                )
                                .text = result.message
                            findViewById<android.view.View>(com.example.fixnear.R.id.splashRetry)
                                .visibility = android.view.View.VISIBLE
                            findViewById<android.view.View>(com.example.fixnear.R.id.splashLogin)
                                .visibility = android.view.View.VISIBLE
                        }
                }
            } finally {
                checking = false
                findViewById<android.view.View>(com.example.fixnear.R.id.splashLoading).visibility =
                    android.view.View.GONE
            }
        }
    }
}
