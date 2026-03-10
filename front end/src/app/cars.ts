import { Injectable, inject } from '@angular/core';
import { HttpClient } from "@angular/common/http";
import { environment } from '../environments/environment';

//servicio para consumir la api de cars, se inyecta en el componente app.ts
@Injectable({
  providedIn: 'root',
})
export class Cars {
  
  private http = inject(HttpClient);
  private apiURL = environment.apiURL + '/api/cars';
 
  public GetCars() {
    return this.http.get<any>(this.apiURL);
  }

}
