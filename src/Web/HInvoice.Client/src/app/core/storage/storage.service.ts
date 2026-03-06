import { Injectable, inject, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';

export type StorageType = 'local' | 'session';

@Injectable({ providedIn: 'root' })
export class StorageService {
  private readonly platformId = inject(PLATFORM_ID);
  private readonly isBrowser = isPlatformBrowser(this.platformId);

  private readonly PREFIX = 'hinvoice_';

  private get storage(): Storage | null {
    return this.isBrowser ? window.localStorage : null;
  }

  private formatKey(k: string): string {
    return k.startsWith(this.PREFIX) ? k : `${this.PREFIX}${k}`;
  }

  get<T>(key: string, type: StorageType = 'local', secure = false): T | null {
    if (!this.isBrowser) return null;
    
    const storage = type === 'local' ? window.localStorage : window.sessionStorage;
    const raw = storage.getItem(this.formatKey(key));
    
    if (!raw) return null;

    try {
      const value = secure 
        ? decodeURIComponent(escape(window.atob(raw))) 
        : raw;
        
      return JSON.parse(value) as T;
    } catch (e) {
      console.error(`Storage parse error for key: ${key}`, e);
      this.remove(key, type);
      return null;
    }
  }

  set<T>(key: string, value: T, type: StorageType = 'local', secure = false): void {
    if (!this.isBrowser) return;

    try {
      const storage = type === 'local' ? window.localStorage : window.sessionStorage;
      const stringified = JSON.stringify(value);
      
      const finalValue = secure 
        ? window.btoa(unescape(encodeURIComponent(stringified))) 
        : stringified;
        
      storage.setItem(this.formatKey(key), finalValue);
    } catch (e) {
      console.error('Storage write error:', e);
    }
  }

  remove(key: string, type: StorageType = 'local'): void {
    if (!this.isBrowser) return;
    const storage = type === 'local' ? window.localStorage : window.sessionStorage;
    storage.removeItem(this.formatKey(key));
  }

  clear(type: StorageType = 'local'): void {
    if (!this.isBrowser) return;
    const storage = type === 'local' ? window.localStorage : window.sessionStorage;
    
    Object.keys(storage)
      .filter(k => k.startsWith(this.PREFIX))
      .forEach(k => storage.removeItem(k));
  }
}