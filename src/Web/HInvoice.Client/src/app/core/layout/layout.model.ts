export interface MenuItem {
  id?: string;
  label: string;
  icon?: string;
  badge?: string;
  role?: string | string[];
  permission?: string | string[];
  permissionOp?: 'any' | 'all';
  visible?: boolean;
  disabled?: boolean;
  separator?: boolean;
  url?: string;
  routerLink?: string | unknown[];
  target?: '_blank' | '_self' | '_parent' | '_top';
  items?: MenuItem[];
  expanded?: boolean;
  onClick?: () => void;
  style?: Record<string, unknown>;
  tooltip?: string;
  tooltipPosition?: 'top' | 'bottom' | 'left' | 'right';
}