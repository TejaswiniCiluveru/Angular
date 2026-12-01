import { Component, signal, effect } from '@angular/core';
import { Subscription } from './headerinterface.component';
import { initialData } from './headerinterface.component';
import { Field, form } from '@angular/forms/signals';

@Component({
  selector: 'app-header',
  imports: [Field],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss'
})
export class HeaderComponent { 
  subscribeModel = signal<Subscription>(initialData)
  subscribeForm =form(this.subscribeModel)
  eff = effect(() =>
    console.log('Email:', this.subscribeModel().email));

}


