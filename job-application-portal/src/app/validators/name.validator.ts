
import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function nameValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;

    if (!value) {
      return null;
    }

    const namePattern = /^[A-Za-z]+(?: [A-Za-z]+)*$/;

    return namePattern.test(value.trim()) && value === value.trim()
      ? null
      : { invalidName: true };
  };
}
