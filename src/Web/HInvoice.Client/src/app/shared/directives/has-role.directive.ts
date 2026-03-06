import {
  Directive,
  TemplateRef,
  ViewContainerRef,
  effect,
  inject,
  input,
} from '@angular/core';
import { AuthService } from '../../core/auth/auth.service';

@Directive({
  selector: '[hasPermission]',
  standalone: true,
})
export class HasPermissionDirective {
  private readonly templateRef = inject(TemplateRef<unknown>);
  private readonly viewContainer = inject(ViewContainerRef);
  private readonly auth = inject(AuthService);

  readonly hasPermission = input.required<string | string[]>();
  readonly hasPermissionElse = input<TemplateRef<unknown> | null>(null);

  constructor() {
    effect(() => {
      const isAuth = this.auth.isAuthenticated();
      const userPermissions = this.auth.permissions();
      const required = this.hasPermission();

      const allowed =
        isAuth && this.checkPermissions(userPermissions, required);

      this.viewContainer.clear();

      if (allowed) {
        this.viewContainer.createEmbeddedView(this.templateRef);
      } else {
        const elseTpl = this.hasPermissionElse();
        if (elseTpl) {
          this.viewContainer.createEmbeddedView(elseTpl);
        }
      }
    });
  }

  private checkPermissions(
    userPermissions: readonly string[],
    required: string | string[]
  ): boolean {
    const needed = Array.isArray(required) ? required : [required];
    return needed.some(p => userPermissions.includes(p));
  }
}