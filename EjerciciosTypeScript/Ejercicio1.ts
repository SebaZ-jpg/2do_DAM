// Declaramos una constante de tipo texto con el nombre
const nombre: string = "Monkey D. Luffy";
// Declaramos una constante de tipo número con la recompensa (entero, sin decimales)
const recompensa: number = 3000000000;
// Declaramos una constante booleana que indica si es capitán
const esCapitan: boolean = true;
// Función que recibe un texto o null y devuelve siempre un texto
function mostrarApodo(apodo: string | null): string {
  // Si apodo es null (o undefined) usamos el texto por defecto
  return apodo ?? "sin apodo";
}
// Imprimimos la ficha; el ternario convierte el booleano en "sí" o "no"
console.log(
  `${nombre} | recompensa: ${recompensa} | capitán: ${esCapitan ? "sí" : "no"}`,
);
// Caso límite: el apodo es null
console.log(`Apodo: ${mostrarApodo(null)}`);
// Caso normal: el apodo tiene valor
console.log(`Apodo: ${mostrarApodo("Sombrero de Paja")}`);

// para ejecutar usar primero: npm i -D tsx
// y luego ejecutar el comando: npx tsx (EjerciciosTypeScript/(nombre del archivo))
