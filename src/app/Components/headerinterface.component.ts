export interface Subscription { 
  email: string;
  firstName: string;
  lastName: string;
  age: Number;
  captcha: string;
}

export const initialData: Subscription = {
  email: '',
  firstName: '',
  lastName: '',
  age: NaN,
  captcha: '',

}