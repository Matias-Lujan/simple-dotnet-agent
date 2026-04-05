namespace PrimerAgenteReal.Models;

public record ChatMessage(String Role, String Content);
// record en lugar de class es una forma de definir un tipo de datos inmutable,
// es decir, una vez creado un objeto de este tipo,
// sus propiedades no pueden ser modificadas.
// Esto es útil para representar datos que no deben cambiar después de su creación,
// como mensajes de chat en este caso.