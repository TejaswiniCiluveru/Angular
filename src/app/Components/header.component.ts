
import { Component, signal, effect, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';

import {
  FormField,
  form,
  required,
  email,
  min,
  max
} from '@angular/forms/signals';

import {
  Subscription,
  initialData
} from './headerinterface.component';

@Component({
  selector: 'app-header',
  imports: [FormField],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss'
})
  
export class HeaderComponent {

  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5289/api/subscriptions';

  subscribeModel = signal<Subscription>(initialData);

  subscribeForm = form(this.subscribeModel, (path) => {

    required(path.email);
    email(path.email);

    min(path.age, 1);
    max(path.age, 120);

    required(path.comment);

  });

  // Submit subscriber information to .NET API
  onSubmit(event: Event) {

    event.preventDefault();

    const formData = this.subscribeModel();

    const subscriberData = {
      name: formData.firstName,
      lastName: formData.lastName,
      email: formData.email,
      age: Number(formData.age),
      comment: formData.comment
    };

    console.log('Sending subscriber data:', subscriberData);

    this.http.post(this.apiUrl, subscriberData).subscribe({

      next: (response) => {
        console.log('Subscriber saved successfully:', response);
        alert('Subscription successful!');

        this.subscribeModel.set(initialData);
      },

      error: (error) => {
        console.error('Error saving subscriber:', error);
        alert('Subscription failed! Please try again.');
      }

    });
  }

  eff = effect(() =>
    console.log('Email:', this.subscribeModel().email)
  );

}
