import { Component, Input, signal } from '@angular/core';


@Component({
  selector: 'h-footer',
  standalone: true,
  templateUrl: './footer.component.html',
})
export class FooterComponent {
  @Input() version: string = '1.0.0';
  
  currentYear = signal(new Date().getFullYear());
}
