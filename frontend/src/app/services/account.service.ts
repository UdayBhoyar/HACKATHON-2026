import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from './auth.service';

export interface Beneficiary {
  id: number;
  name: string;
  accountNumber: string;
  bankName: string;
  ifscCode: string;
}

export interface Transaction {
  id: number;
  beneficiaryName: string;
  beneficiaryAccountNumber: string;
  beneficiaryBankName: string;
  amount: number;
  transactionDate: string;
  status: string;
}

export interface AccountDetails {
  customerName: string;
  accountNumber: string;
  balance: number;
}

@Injectable({
  providedIn: 'root'
})
export class AccountService {
  private readonly http = inject(HttpClient);
  private readonly authService = inject(AuthService);
  private readonly apiUrl = 'http://localhost:5190';

  private getOptions() {
    const token = this.authService.getToken();
    return {
      headers: {
        Authorization: `Bearer ${token}`
      }
    };
  }

  public getAccountDetails(): Observable<AccountDetails> {
    return this.http.get<AccountDetails>(`${this.apiUrl}/accounts`, this.getOptions());
  }

  public addBeneficiary(name: string, accountNumber: string, bankName: string, ifscCode: string): Observable<any> {
    const body = { name, accountNumber, bankName, ifscCode };
    return this.http.post(`${this.apiUrl}/beneficiary/add`, body, this.getOptions());
  }

  public listBeneficiaries(): Observable<Beneficiary[]> {
    return this.http.get<Beneficiary[]>(`${this.apiUrl}/beneficiary/list`, this.getOptions());
  }

  public transferFunds(beneficiaryId: number, amount: number): Observable<{ message: string, newBalance: number }> {
    const body = { beneficiaryId, amount };
    return this.http.post<{ message: string, newBalance: number }>(`${this.apiUrl}/transfer`, body, this.getOptions());
  }

  public getTransactions(): Observable<Transaction[]> {
    return this.http.get<Transaction[]>(`${this.apiUrl}/transactions`, this.getOptions());
  }
}
