
import { apiClient } from '../../../api/apiClient'
import type {
  HabitoGlobal,
  CrearHabitoGlobalDto,
} from '../types/habito.types'

export { apiClient }

const autorizacion = (token: string) => ({ Authorization: `Bearer ${token}` })

export const obtenerHabitosGlobalesAsync = async (token: string, signal: AbortSignal): Promise<HabitoGlobal[]> => {
  const respuesta = await apiClient.get<HabitoGlobal[]>('/habitos', { headers: autorizacion(token), signal })

  if (!Array.isArray(respuesta.data)) {
    throw new Error('La respuesta recibida no es un arreglo JSON vlido.')
  }

  return respuesta.data
}

// 2. POST: Crear un nuevo hábito en PostgreSQL
export const crearHabitoGlobalAsync = async (
  token: string,
  nuevoHabito: CrearHabitoGlobalDto
): Promise<HabitoGlobal> => {
  const respuesta = await apiClient.post<HabitoGlobal>(
    '/habitos',
    nuevoHabito,
    { headers: autorizacion(token) }
  )

  return respuesta.data
}

export const actualizarHabitoGlobalAsync = async (
  token: string,
  id: number,
  cambios: CrearHabitoGlobalDto
): Promise<void> => {
  await apiClient.put(`/habitos/${id}`, cambios, { headers: autorizacion(token) })
}

export const eliminarHabitoGlobalAsync = async (
  token: string,
  id: number
): Promise<void> => {
  await apiClient.delete(`/habitos/${id}`, { headers: autorizacion(token) })
}
