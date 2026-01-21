import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class ToastService {
  constructor(){
    this.createToastContainer();
  }
  
  private createToastContainer(){
    if(!document.getElementById('toast-container')){
      const container = document.createElement('div');
      container.id = 'toast-container';
      container.className = 'toast toast-bottom toast-end';
      document.body.appendChild(container);
    }
  }

  private createToastElement(messages: string | string[], alertClass: string, duration = 5000) {
    const toastContainer = document.getElementById('toast-container');
    if (!toastContainer) return;

    const toast = document.createElement('div');
    toast.classList.add('alert', alertClass, 'shadow-lg');

    const messageHtml = Array.isArray(messages)
      ? `<ul class="list-disc ml-4">${messages.map(m => `<li>${m}</li>`).join('')}</ul>`
      : `<span>${messages}</span>`;

    toast.innerHTML = `
      ${messageHtml}
      <button class="ml-4 btn btn-sm btn-ghost">x</button>
    `;

    toast.querySelector("button")?.addEventListener("click", () => {
      toastContainer.removeChild(toast);
    });

    toastContainer.appendChild(toast);

    setTimeout(() => {
      if (toastContainer.contains(toast)) {
        toastContainer.removeChild(toast);
      }
    }, duration);
  }

  success(message: string | string[], duration?: number) {
    this.createToastElement(message, 'alert-success', duration);
  }

  error(message: string | string[], duration?: number) {
    this.createToastElement(message, 'alert-error', duration);
  }

  warning(message: string | string[], duration?: number) {
    this.createToastElement(message, 'alert-warning', duration);
  }

  info(message: string | string[], duration?: number) {
    this.createToastElement(message, 'alert-info', duration);
  }
}
