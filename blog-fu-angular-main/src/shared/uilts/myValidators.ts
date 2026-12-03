import { AbstractControl, ValidationErrors } from "@angular/forms";

/**
 * Customize the validation class
 */
export class MyValidators {
  //Check the email or account format
  static checkEmailOrAccount(control: AbstractControl): ValidationErrors {
    const emailCheck = /^([A-Za-z0-9_\-\.])+\@([A-Za-z0-9_\-\.])+\.([A-Za-z]{2,4})$/;
    const accountCheck = /^[0-9]+$/;
    if (emailCheck.test(control.value) || accountCheck.test(control.value)) {
      return {

      }
    }
    return {
      checkEmailOrAccount: true, error: true
    }

  }
  /**
   * Verify that there are Spaces
   * @param control
   * @returns
   */
  static checkBlank(control: AbstractControl): ValidationErrors {
    if (control?.value?.indexOf(" ") === -1) {
      return {}
    }
    return { checkBlank: true, error: true }
  }
  /**
   * Password format validation
   * @param control
   * @returns
   */
  static checkPassword(control: AbstractControl): ValidationErrors {
    const passwordCheck = /^(?=.*\d)(?=.*[a-z])(?=.*[A-Z]).{6,18}$/
    if (passwordCheck.test(control.value)) {
      return {}
    }
    return { checkPassword: true, error: true }
  }
  /**
   * Validation can only be numeric
   * @param control
   * @returns
   */
  static checkNumber(control: AbstractControl): ValidationErrors {
    const numberCheck = /^([0-9]+)/
    if (numberCheck.test(control.value)) {
      return {}
    }
    return { checkNumber: true, error: true }
  }
}
