import { Injectable, signal, computed, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';

export interface UserSession {
  token: string;
  customerName: string;
  accountNumber: string;
  balance: number;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly apiUrl = 'http://localhost:5190';
  
  private readonly sessionSignal = signal<UserSession | null>(null);
  
  public readonly currentUser = computed(() => this.sessionSignal());
  public readonly isAuthenticated = computed(() => this.sessionSignal() !== null);

  constructor() {
    const savedSession = localStorage.getItem('apex_banking_session');
    if (savedSession) {
      try {
        this.sessionSignal.set(JSON.parse(savedSession));
      } catch {
        this.logout();
      }
    }
  }

  public login(customerId: string, password: string): Observable<UserSession> {
    return this.http.post<UserSession>(`${this.apiUrl}/login`, { customerId, password }).pipe(
      tap(session => {
        localStorage.setItem('apex_banking_session', JSON.stringify(session));
        this.sessionSignal.set(session);
      })
    );
  }

  public logout(): void {
    const session = this.sessionSignal();
    if (session) {
      this.http.post(`${this.apiUrl}/logout`, {}, {
        headers: { Authorization: `Bearer ${session.token}` }
      }).subscribe({
        next: () => {},
        error: () => {}
      });
    }
    
    localStorage.removeItem('apex_banking_session');
    this.sessionSignal.set(null);
    this.router.navigate(['/login']);
  }

  public getToken(): string | null {
    return this.sessionSignal()?.token || null;
  }

  public updateBalance(newBalance: number): void {
    const current = this.sessionSignal();
    if (current) {
      const updated = { ...current, balance: newBalance };
      localStorage.setItem('apex_banking_session', JSON.stringify(updated));
      this.sessionSignal.set(updated);
    }
  }
}
