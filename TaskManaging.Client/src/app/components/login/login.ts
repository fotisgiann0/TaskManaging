import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth';
import { Router } from '@angular/router';

@Component({
  imports: [FormsModule],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {
  email = '';
password = '';
loginError = '';

constructor(
  private authService: AuthService,
  private router: Router
) {}
onSubmit(): void {
  this.loginError = '';

  this.authService.login(this.email, this.password).subscribe({
    next: (response) => {
  this.authService.saveToken(response.token);
  this.router.navigate(['/tasks']);
},
    error: (error) => {
      this.loginError = 'Invalid email or password.';
      console.error(error);
    }
  });
}
}
