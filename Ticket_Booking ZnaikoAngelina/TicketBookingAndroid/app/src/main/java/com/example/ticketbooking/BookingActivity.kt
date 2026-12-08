
package com.example.ticketbooking

import android.os.Bundle
import android.widget.LinearLayout
import android.widget.TextView
import androidx.appcompat.app.AppCompatActivity

class BookingActivity : AppCompatActivity() {

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        val name = intent.getStringExtra("eventName")
        val price = intent.getIntExtra("eventPrice", 0)

        val layout = LinearLayout(this)
        layout.orientation = LinearLayout.VERTICAL
        layout.setPadding(30, 50, 30, 30)

        val title = TextView(this)
        title.text = "Бронирование билета"
        title.textSize = 24f

        val message = TextView(this)
        message.text = "Вы успешно забронировали билет!\n\n" +
                "Мероприятие: $name\n" +
                "Стоимость: $price руб."
        message.textSize = 20f

        layout.addView(title)
        layout.addView(message)

        setContentView(layout)
    }
}

