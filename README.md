# Practica-de-la-pizzeria

**Estudiante:** Fausto Junior Moreno Santana
**Matrícula:** 2025-1582
**Materia:** Programación Básica

## Descripción del Programa
Aplicación de Windows Forms en C# que registra pedidos de la pizzería La Toscana. Organiza los controles con `Panel` y `GroupBox` y calcula el total a pagar según el tamaño, los extras, la cantidad y el tipo de entrega.

## Datos de entrada
- Nombre completo y teléfono 
- Cantidad de 1 a 20 
- Tamaño: Personal RD$250, Mediana RD$450 o Familiar RD$700
- Extras por pizza: Queso extra RD$80, Pepperoni RD$100, Vegetales RD$60
- Entrega: Para llevar (5 % de descuento), A domicilio (recargo RD$150) o En el local (sin cambio)

## Proceso
1. Valida que el nombre y el teléfono no estén vacíos y que haya un tamaño y una entrega seleccionados.
2. Subtotal = (tamaño + extras) × cantidad.
3. Descuento = 5 % del subtotal si es para llevar. Recargo = RD$150 si es a domicilio.
4. Total = subtotal − descuento + recargo.

## Salida
Subtotal, descuento, recargo y total con dos decimales.
Ejemplo: 2 pizzas medianas con queso extra y pepperoni, para llevar → subtotal RD$ 1,260.00, descuento RD$ 63.00, recargo RD$ 0.00, **total RD$ 1,197.00**.

## Capturas
- Estado inicial:
- <img width="805" height="840" alt="image" src="https://github.com/user-attachments/assets/70038edd-78b3-42bc-8330-1c456c51416b" />

- Con un cálculo realizado:
- <img width="815" height="828" alt="image" src="https://github.com/user-attachments/assets/65f28670-451e-4d04-9cb5-96c9e26d442c" />

- Con un mensaje de validación:
- <img width="815" height="829" alt="image" src="https://github.com/user-attachments/assets/313c2909-33e0-47a5-b91d-11412ae12fd2" />

