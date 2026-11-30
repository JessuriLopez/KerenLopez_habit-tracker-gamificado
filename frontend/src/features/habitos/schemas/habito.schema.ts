
import { z } from 'zod'

// Reglas de validación para crear un hábito
export const crearHabitoGlobalSchema = z.object({
  nombre: z
    .string()
    .refine(nombre => !/^\p{White_Space}*$/u.test(nombre), 'El nombre del hábito no puede estar vacío.')
    .min(3, 'El hábito debe tener al menos 3 caracteres.')
    .max(100, 'El hábito es demasiado largo.'),
})

// Tipo TypeScript generado automáticamente desde Zod
export type CrearHabitoGlobalSchemaType = z.infer<
  typeof crearHabitoGlobalSchema
>
