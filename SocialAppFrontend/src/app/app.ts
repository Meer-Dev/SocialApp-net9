
import { NgFor } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, inject, type OnInit } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  imports: [NgFor],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit{
  // protected readonly title = signal('SocialAppFrontend');
  title = "client";
  http = inject(HttpClient);
  users: any;

  ngOnInit() {
  this.http.get('http://localhost:5000/api/users').subscribe({
    next: response => {
      console.log('Response:', response); // Add this to see what you're getting
      this.users = response;
    },
    error: (error) => {
      console.error('Error fetching users:', error);
    },
    complete: () => {
      console.log('User fetch complete');
    }
  });
}
}
