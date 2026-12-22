
import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function passwordStrengthValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const password = control.value;

    if (!password) {
      return null;
    }

    const errors: ValidationErrors = {};

    if (password.length < 6) {
      errors['minLength'] = true;
    }

    if (!/[A-Z]/.test(password)) {
      errors['uppercase'] = true;
    }

    if (!/[a-z]/.test(password)) {
      errors['lowercase'] = true;
    }

    if (!/[0-9]/.test(password)) {
      errors['number'] = true;
    }

    if (!/[^A-Za-z0-9\s]/.test(password)) {
      errors['specialCharacter'] = true;
    }

    if (/\s/.test(password)) {
      errors['whitespace'] = true;
    }

    return Object.keys(errors).length ? errors : null;
  };
}
