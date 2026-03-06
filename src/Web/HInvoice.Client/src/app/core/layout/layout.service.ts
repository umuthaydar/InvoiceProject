import { Injectable, PLATFORM_ID, computed, effect, inject, signal, OnDestroy } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { StorageService } from '../storage';

export interface LayoutState {
  sidebarCollapsed: boolean;
  sidebarVisible: boolean;
  darkMode: boolean;
  menuMode: 'static' | 'overlay' | 'slim';
}

const INITIAL_STATE: LayoutState = {
  sidebarCollapsed: false,
  sidebarVisible: false,
  darkMode: false,
  menuMode: 'static',
};

const STORAGE_KEY = 'app_layout_config';
const MOBILE_BREAKPOINT = 1024;

@Injectable({ providedIn: 'root' })
export class LayoutService implements OnDestroy {
  private readonly platformId = inject(PLATFORM_ID);
  private readonly isBrowser = isPlatformBrowser(this.platformId);
  private readonly storage = inject(StorageService);

  private readonly _state = signal<LayoutState>(this.loadInitialState());
  private readonly _isMobile = signal(false);

  readonly state = this._state.asReadonly();
  readonly isMobile = this._isMobile.asReadonly();

  readonly isDesktop = computed(() => !this._isMobile());
  readonly darkMode = computed(() => this._state().darkMode);
  readonly isSidebarOpen = computed(() =>
    this._isMobile() ? this._state().sidebarVisible : !this._state().sidebarCollapsed
  );

  readonly layoutClasses = computed(() => ({
    'layout-mobile': this._isMobile(),
    'layout-desktop': !this._isMobile(),
    'layout-dark': this._state().darkMode,
    'layout-sidebar-collapsed': this._state().sidebarCollapsed && !this._isMobile(),
    'layout-sidebar-active': this._state().sidebarVisible && this._isMobile(),
  }));

  private resizeListener?: () => void;

  constructor() {
    if (this.isBrowser) this.initResponsiveListener();

    effect(() => this.storage.set(STORAGE_KEY, this._state()));

    effect(() => {
      if (!this.isBrowser) return;
      const html = document.documentElement;
      this._state().darkMode ? html.classList.add('dark') : html.classList.remove('dark');
    });

    effect(() => {
      if (this._isMobile() && this._state().sidebarVisible) {
        this._state.update(s => ({ ...s, sidebarVisible: false }));
      }
    });
  }

  toggleSidebar(): void {
    this._state.update(s => this._isMobile()
      ? { ...s, sidebarVisible: !s.sidebarVisible }
      : { ...s, sidebarCollapsed: !s.sidebarCollapsed }
    );
  }

  closeSidebar(): void {
    this._state.update(s => ({ ...s, sidebarVisible: false }));
  }

  toggleDarkMode(): void {
    this._state.update(s => ({ ...s, darkMode: !s.darkMode }));
  }

  resetLayout(): void {
    this._state.set(INITIAL_STATE);
  }

  private loadInitialState(): LayoutState {
    const stored = this.storage.get<LayoutState>(STORAGE_KEY);
    if (stored) return { ...INITIAL_STATE, ...stored };

    if (this.isBrowser) {
      const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
      return { ...INITIAL_STATE, darkMode: prefersDark };
    }

    return INITIAL_STATE;
  }

  private initResponsiveListener(): void {
    this.checkViewport();
    this.resizeListener = () => this.checkViewport();
    window.addEventListener('resize', this.resizeListener);
  }

  private checkViewport(): void {
    const isMobileNow = window.innerWidth < MOBILE_BREAKPOINT;
    if (this._isMobile() !== isMobileNow) this._isMobile.set(isMobileNow);
  }

  ngOnDestroy(): void {
    if (this.isBrowser && this.resizeListener) {
      window.removeEventListener('resize', this.resizeListener);
    }
  }
}