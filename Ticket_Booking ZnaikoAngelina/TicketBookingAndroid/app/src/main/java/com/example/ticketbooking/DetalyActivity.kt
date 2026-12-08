
package com.example.ticketbooking

import android.content.Intent
import android.os.Bundle
import android.widget.Button
import android.widget.LinearLayout
import android.widget.TextView
import androidx.appcompat.app.AppCompatActivity

class DetailActivity : AppCompatActivity() {

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        val name = intent.getStringExtra("eventName")
        val price = intent.getIntExtra("eventPrice", 0)

        val layout = LinearLayout(this)
        layout.orientation = LinearLayout.VERTICAL
        layout.setPadding(30, 50, 30, 30)

        val title = TextView(this)
        title.text = "Информация о мероприятии"
        title.textSize = 24f

        val event = TextView(this)
        event.text = "Мероприятие: $name\nСтоимость: $price руб."
        event.textSize = 20f

        val button = Button(this)
        button.text = "Забронировать"

        layout.addView(title)
        layout.addView(event)
        layout.addView(button)

        setContentView(layout)

        button.setOnClickListener {
            val intent = Intent(this, BookingActivity::class.java)
            intent.putExtra("eventName", name)
            intent.putExtra("eventPrice", price)
            startActivity(intent)
        }
    }
}
