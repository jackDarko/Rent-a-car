import { Component, inject, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HttpClientModule } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { Cars } from './cars';
import {Home} from './home/home';
import { Nav} from './nav/nav';
import { Filtler } from './filtler/filtler';

   
@Component({
  selector: 'app-root',
  imports: [RouterOutlet, CommonModule, HttpClientModule, Home, Nav, Filtler],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
//aqui inyectamos el servicio de cars para consumir la api, y luego en el constructor hacemos la consulta a la api y guardamos los datos en la variable carros para mostrarlos en el html
export class App {
  CarService = inject(Cars);
  carros : any[] = [];

  constructor() {
    this.CarService.GetCars().subscribe(datos => {
      this.carros = datos;
   });
  }
}
