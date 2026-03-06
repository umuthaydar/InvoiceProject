import { MenuItem } from "./layout.model";

export interface ToolbarAction {
  label: string;
  icon?: string;
  onClick: () => void;
  disabled?: boolean;
  severity?: 'success' | 'info' | 'warning' | 'danger' | 'secondary' | 'contrast';
}

export interface ToolbarDropdown {
  label: string;
  icon?: string;
  onClick: () => void;
  items: MenuItem[];
}

export interface ToolbarConfig {
  title?: string;
  breadcrumbs?: MenuItem[];
  actions?: ToolbarAction[];
  dropdowns?: ToolbarDropdown[];
  showSearch?: boolean;
  searchPlaceholder?: string;
}