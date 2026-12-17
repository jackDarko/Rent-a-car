import { Component, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Cars } from '../cars';
import { FormsModule } from '@angular/forms';


@Component({
  selector: 'app-filtler',
  standalone: true,
  imports: [CommonModule,FormsModule],
  templateUrl: './filtler.html',
  styleUrl: './filtler.css',
  
})
export class Filtler {

  CarService = inject(Cars);
  private cdr = inject(ChangeDetectorRef);

  carros: any[] = [];

  currentPage: number = 1; // 🔥 IMPORTANTE (antes estaba en 2)
  itemsPerPage: number = 12;

  // 🔥 FILTROS
  maxPrice: number = 500;
  selectedTransmission: string = '';
  selectedFuels: string[] = [];

  fuelTypes = ['Electric', 'Hybrid', 'Gasoline', 'Diesel'];

 constructor() {
  this.CarService.GetCars().subscribe({
    next: (datos) => {
      this.carros = datos.$values ?? datos;
      this.currentPage = 1;

      console.log('Vehículos recibidos:', this.carros.length);

      this.cdr.markForCheck();
    },
    error: (error) => {
      console.error('Error al cargar vehículos:', error);
    }
  });
}

  // 🔥 TOTAL PÁGINAS (CON FILTRO)
  get totalPages(): number {
    return Math.ceil(this.filteredCars.length / this.itemsPerPage);
  }

  get totalPagesArray(): number[] {
    return Array(this.totalPages).fill(0).map((_, i) => i + 1);
  }

  // 🔥 FILTRO CENTRAL (AQUÍ PASA TODO)
  get filteredCars() {
    let filtered = this.carros;

    // PRECIO
    filtered = filtered.filter(car => car.pricePerDay <= this.maxPrice);

    // TRANSMISIÓN
    if (this.selectedTransmission) {
      filtered = filtered.filter(car => car.transmission === this.selectedTransmission);
    }

    // COMBUSTIBLE
    if (this.selectedFuels.length > 0) {
      filtered = filtered.filter(car => this.selectedFuels.includes(car.fuelType));
    }

    return filtered;
  }

  // 🔥 PAGINACIÓN SOBRE FILTRADOS
  get paginatedCars() {
    const start = (this.currentPage - 1) * this.itemsPerPage;
    return this.filteredCars.slice(start, start + this.itemsPerPage);
  }

  // 🔥 NAVEGACIÓN
  goToPage(page: number) {
    this.currentPage = page;
  }

  nextPage() {
    if (this.currentPage < this.totalPages) {
      this.currentPage++;
    }
  }

  prevPage() {
    if (this.currentPage > 1) {
      this.currentPage--;
    }
  }

  // 🔥 EVENTOS DE FILTRO
  setTransmission(type: string) {
    this.selectedTransmission = type;
    this.currentPage = 1; // reset
  }

  toggleFuel(fuel: string) {
    if (this.selectedFuels.includes(fuel)) {
      this.selectedFuels = this.selectedFuels.filter(f => f !== fuel);
    } else {
      this.selectedFuels.push(fuel);
    }
    this.currentPage = 1; // reset
    
  }
}