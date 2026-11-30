import { isAxiosError } from 'axios'

function esObjeto(valor: unknown): valor is Record<string, unknown> {
  return typeof valor === 'object' && valor !== null && !Array.isArray(valor)
}

function esMensaje(valor: unknown): valor is string {
  return typeof valor === 'string' && valor.trim().length > 0
}

export function extraerMensajeErrorBackend(error: unknown): string {
  if (!isAxiosError<unknown>(error)) {
    return error instanceof Error ? error.message : 'Error inesperado en la aplicación.'
  }

  if (!error.response) {
    return 'No se recibió respuesta del servidor. Vuelva a intentarlo.'
  }

  const { status, data } = error.response
  const prefijo = `[HTTP ${status}]`

  if (Array.isArray(data)) {
    const resultados: unknown[] = data
    const mensajes = resultados
      .map(resultado => esObjeto(resultado) ? resultado.errorMessage : undefined)
      .filter(esMensaje)
    if (mensajes.length > 0) return `${prefijo} ${mensajes.join(' | ')}`
  }

  if (esMensaje(data)) return `${prefijo} ${data}`

  if (esObjeto(data)) {
    if (esObjeto(data.errors)) {
      const mensajes = Object.values(data.errors).flat().filter(esMensaje)
      if (mensajes.length > 0) return `${prefijo} ${mensajes.join(' | ')}`
    }

    const mensaje = [data.error, data.mensaje, data.message, data.detail, data.title].find(esMensaje)
    if (mensaje) return `${prefijo} ${mensaje}`
  }

  return `${prefijo} El servidor .NET rechazó la operación.`
}
