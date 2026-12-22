
import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function emailDomainValidator(
  allowedDomains: string[] = ['gmail.com', 'outlook.com', 'yahoo.com']
): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;

    if (!value) {
      return null;
    }

    const email = value.trim().toLowerCase();
    const domain = email.split('@')[1];

    return domain && allowedDomains.map(d => d.toLowerCase()).includes(domain)
      ? null
      : { invalidEmailDomain: true };
  };
}
