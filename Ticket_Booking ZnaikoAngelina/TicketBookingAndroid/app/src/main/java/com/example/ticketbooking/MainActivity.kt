
package com.example.ticketbooking

import android.content.Intent
import android.os.Bundle
import android.widget.Button
import androidx.appcompat.app.AppCompatActivity

class MainActivity : AppCompatActivity() {

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_main)

        val concertButton = findViewById<Button>(R.id.buttonConcert)
        val cinemaButton = findViewById<Button>(R.id.buttonCinema)
        val festivalButton = findViewById<Button>(R.id.buttonFestival)

        concertButton.setOnClickListener {
            openEvent("Концерт", 1500)
        }

        cinemaButton.setOnClickListener {
            openEvent("Кино", 500)
        }

        festivalButton.setOnClickListener {
            openEvent("Фестиваль", 2500)
        }
    }

    private fun openEvent(name: String, price: Int) {
        val intent = Intent(this, DetailActivity::class.java)
        intent.putExtra("eventName", name)
        intent.putExtra("eventPrice", price)
        startActivity(intent)
    }
}
