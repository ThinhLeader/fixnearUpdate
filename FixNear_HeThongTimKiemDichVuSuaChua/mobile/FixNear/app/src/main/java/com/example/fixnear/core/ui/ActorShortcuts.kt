package com.example.fixnear.core.ui

import android.app.Activity
import android.content.Intent
import android.view.View
import android.view.ViewGroup
import android.widget.LinearLayout
import android.widget.ScrollView
import com.example.fixnear.R
import com.example.fixnear.features.shared.assistant.AssistantActivity
import com.example.fixnear.features.shared.assistant.DiagnosisActivity
import com.example.fixnear.features.shared.operations.WorkflowHubActivity
import com.example.fixnear.features.shared.warranty.WarrantyCenterActivity

/** Cùng một lối vào nghiệp vụ trên bốn trang chủ, không phụ thuộc cây binding từng actor. */
object ActorShortcuts {
    fun attach(
        activity: Activity,
        root: View,
        customer: Boolean = false,
        hideConfiguration: Boolean = false,
        onAllClick: (() -> Unit)? = null,
    ) {
        fun scroll(view: View): ScrollView? {
            if (view is ScrollView) return view
            if (view is ViewGroup)
                for (i in 0 until view.childCount) {
                    scroll(view.getChildAt(i))?.let {
                        return it
                    }
                }
            return null
        }
        val parent = scroll(root)?.getChildAt(0) as? LinearLayout ?: return
        val panel = activity.layoutInflater.inflate(R.layout.layout_actor_shortcuts, parent, false)
        parent.addView(panel, minOf(2, parent.childCount))
        fun bind(id: Int, destination: Class<*>) {
            panel.findViewById<View>(id).setOnClickListener {
                activity.startActivity(Intent(activity, destination))
            }
        }
        bind(R.id.shortcutAssistant, AssistantActivity::class.java)
        if (hideConfiguration) {
            panel.findViewById<View>(R.id.shortcutWarranty).visibility = View.GONE
        } else if (com.example.fixnear.core.session.SessionManager(activity).getRoleType() == 2) {
            (panel.findViewById<View>(R.id.shortcutWarranty) as? android.widget.TextView)?.text =
                "Cấu hình bảo hành"
            panel.findViewById<View>(R.id.shortcutWarranty).setOnClickListener {
                val shop = activity.intent.getIntExtra("SHOP_ID", 0)
                activity.startActivity(
                    Intent(
                        activity,
                        if (shop > 0)
                            com.example.fixnear.features.shared.warranty
                                .WarrantyPoliciesActivity::class
                                .java
                        else WorkflowHubActivity::class.java,
                    )
                        .putExtra("SHOP_ID", shop)
                )
            }
        } else bind(R.id.shortcutWarranty, WarrantyCenterActivity::class.java)
        if (onAllClick != null) {
            panel.findViewById<View>(R.id.shortcutWorkspace).setOnClickListener {
                onAllClick()
            }
        } else {
            bind(R.id.shortcutWorkspace, WorkflowHubActivity::class.java)
        }
        bind(
            R.id.shortcutNotifications,
            com.example.fixnear.features.shared.notification.NotificationCenterActivity::class.java,
        )
        panel.findViewById<View>(R.id.shortcutDiagnosis).apply {
            visibility = if (customer) View.VISIBLE else View.GONE
            setOnClickListener {
                activity.startActivity(Intent(activity, DiagnosisActivity::class.java))
            }
        }
    }
}
