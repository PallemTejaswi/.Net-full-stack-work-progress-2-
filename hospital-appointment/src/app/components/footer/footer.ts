
import { Component } from '@angular/core';

@Component({
  selector: 'app-footer',
  standalone: true,
  imports: [],
  templateUrl: './footer.html',
  styleUrl: './footer.css'
})
export class Footer {

  hospitalName: string = 'City Care Hospital';

  phone: string = '+91 98765 43210';

  email: string = 'care@citycarehospital.com';

  address: string = 'Gudlavalleru, Andhra Pradesh';

  year: number = new Date().getFullYear();

}
