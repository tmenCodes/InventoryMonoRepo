import { Component, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  loginForm = new FormGroup({
    email: new FormControl('', [Validators.required, Validators.email]),
    password: new FormControl('', [Validators.required]),
  });

  isSubmitting = signal(false);
  submitError = signal<string | null>(null);

  onSubmit(): void {
    this.isSubmitting.set(true);
    this.submitError.set(null);

    setTimeout(() => {
      this.isSubmitting.set(false);
      this.submitError.set("Sign-in isn't connected to a backend yet.");
    }, 600);
  }
}
