export interface Subscription { 
  email: string;
  firstName: string;
  lastName: string;
  age: number;
  comment: string;
}

export const initialData: Subscription = {
  email: '',
  firstName: '',
  lastName: '',
  age: NaN,
  comment: '',

}