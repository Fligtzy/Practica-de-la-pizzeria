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
- Estado inicial: `capturas/inicial.png`
- Con un cálculo realizado: `capturas/calculo.png`
- Con un mensaje de validación: `capturas/validacion.png`
