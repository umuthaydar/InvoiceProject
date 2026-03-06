import { Directive, Input, TemplateRef } from '@angular/core';

@Directive({
  selector: 'ng-template[appTableCell]',
  standalone: true,
})
export class TableCellDirective {
  @Input('appTableCell') key!: string;

  constructor(public readonly template: TemplateRef<{ $implicit: unknown }>) {}
}
