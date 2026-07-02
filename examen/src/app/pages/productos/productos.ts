import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Producto } from '../../models/producto';
import { Categoria } from '../../models/categoria';
import { ProductosService } from '../../services/producto.service';

@Component({
  selector: 'app-productos',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './productos.html',
  styleUrl: './productos.css'
})
export class ProductosComponent implements OnInit {
  productos: Producto[] = [];
  productosFiltrados: Producto[] = [];
  categorias: Categoria[] = [];

  textoBusqueda = '';
  categoriaSeleccionada = 0;

  constructor(private productosService: ProductosService) {}

  ngOnInit(): void {
    this.cargarCategorias();
    this.cargarProductos();
  }

  cargarProductos(): void {
    this.productosService.getProductos().subscribe({
      next: data => {
        this.productos = data;
        this.productosFiltrados = data;
      },
      error: error => {
        console.error('Error al cargar productos', error);
      }
    });
  }

  cargarCategorias(): void {
    this.productosService.getCategorias().subscribe({
      next: data => {
        this.categorias = data;
      },
      error: error => {
        console.error('Error al cargar categorías', error);
      }
    });
  }

  filtrarProductos(): void {
    const texto = this.textoBusqueda.toLowerCase().trim();

    this.productosFiltrados = this.productos.filter(producto => {
      const coincideNombre = producto.nombre.toLowerCase().includes(texto);
      const coincideCategoria =
        this.categoriaSeleccionada === 0 ||
        producto.categoriaId === Number(this.categoriaSeleccionada);

      return coincideNombre && coincideCategoria;
    });
  }
}