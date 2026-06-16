import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../services/auth.service';
import { AccountService, Beneficiary, Transaction, AccountDetails } from '../services/account.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class DashboardComponent implements OnInit {
  protected readonly authService = inject(AuthService);
  private readonly accountService = inject(AccountService);
  private readonly fb = inject(FormBuilder);

  // Core Data States
  protected readonly accountDetails = signal<AccountDetails | null>(null);
  protected readonly beneficiaries = signal<Beneficiary[]>([]);
  protected readonly transactions = signal<Transaction[]>([]);
  
  protected readonly activeTab = signal<'transfer' | 'beneficiary'>('transfer');

  // Forms
  protected readonly beneficiaryForm: FormGroup = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(3)]],
    accountNumber: ['', [Validators.required, Validators.pattern('^[0-9]{9,18}$')]],
    bankName: ['', [Validators.required]],
    ifscCode: ['', [Validators.required, Validators.pattern('^[A-Za-z]{4}0[A-Za-z0-9]{6}$')]]
  });

  protected readonly transferForm: FormGroup = this.fb.group({
    beneficiaryId: ['', [Validators.required]],
    amount: ['', [Validators.required, Validators.min(1)]]
  });

  // Action Loading & Alert states
  protected readonly isBeneficiaryLoading = signal(false);
  protected readonly beneficiarySuccess = signal<string | null>(null);
  protected readonly beneficiaryError = signal<string | null>(null);

  protected readonly isTransferLoading = signal(false);
  protected readonly transferSuccess = signal<string | null>(null);
  protected readonly transferError = signal<string | null>(null);

  ngOnInit(): void {
    this.loadData();
  }

  private loadData(): void {
    this.accountService.getAccountDetails().subscribe({
      next: (details) => {
        this.accountDetails.set(details);
        this.authService.updateBalance(details.balance);
      },
      error: () => {}
    });

    this.accountService.listBeneficiaries().subscribe({
      next: (list) => this.beneficiaries.set(list),
      error: () => {}
    });

    this.accountService.getTransactions().subscribe({
      next: (txs) => this.transactions.set(txs),
      error: () => {}
    });
  }

  protected setTab(tab: 'transfer' | 'beneficiary'): void {
    this.activeTab.set(tab);
    this.clearAlerts();
  }

  private clearAlerts(): void {
    this.beneficiarySuccess.set(null);
    this.beneficiaryError.set(null);
    this.transferSuccess.set(null);
    this.transferError.set(null);
  }

  protected onAddBeneficiary(): void {
    if (this.beneficiaryForm.invalid) {
      this.beneficiaryForm.markAllAsTouched();
      return;
    }

    this.isBeneficiaryLoading.set(true);
    this.clearAlerts();

    const { name, accountNumber, bankName, ifscCode } = this.beneficiaryForm.value;

    this.accountService.addBeneficiary(name, accountNumber, bankName, ifscCode.toUpperCase()).subscribe({
      next: () => {
        this.isBeneficiaryLoading.set(false);
        this.beneficiarySuccess.set('Beneficiary registered successfully!');
        this.beneficiaryForm.reset();
        this.loadBeneficiaries();
      },
      error: (err) => {
        this.isBeneficiaryLoading.set(false);
        this.beneficiaryError.set(err.error?.message || 'Failed to add beneficiary.');
      }
    });
  }

  protected onTransfer(): void {
    if (this.transferForm.invalid) {
      this.transferForm.markAllAsTouched();
      return;
    }

    this.isTransferLoading.set(true);
    this.clearAlerts();

    const { beneficiaryId, amount } = this.transferForm.value;
    const numericBeneficiaryId = Number(beneficiaryId);

    const currentBalance = this.accountDetails()?.balance || 0;
    if (amount > currentBalance) {
      this.isTransferLoading.set(false);
      this.transferError.set('Insufficient account balance.');
      return;
    }

    this.accountService.transferFunds(numericBeneficiaryId, amount).subscribe({
      next: (res) => {
        this.isTransferLoading.set(false);
        this.transferSuccess.set('Funds transferred successfully!');
        this.transferForm.reset({ beneficiaryId: '', amount: '' });
        
        if (this.accountDetails()) {
          this.accountDetails.set({
            ...this.accountDetails()!,
            balance: res.newBalance
          });
          this.authService.updateBalance(res.newBalance);
        }
        this.loadTransactions();
      },
      error: (err) => {
        this.isTransferLoading.set(false);
        this.transferError.set(err.error?.message || 'Transfer failed.');
      }
    });
  }

  private loadBeneficiaries(): void {
    this.accountService.listBeneficiaries().subscribe(list => this.beneficiaries.set(list));
  }

  private loadTransactions(): void {
    this.accountService.getTransactions().subscribe(txs => this.transactions.set(txs));
  }

  protected onLogout(): void {
    this.authService.logout();
  }
}
