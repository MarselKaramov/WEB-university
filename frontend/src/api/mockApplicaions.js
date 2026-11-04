const tickets = [
  { id: 1, number: 'A-1', title: 'Насос не запускается', status: 'New', description: 'Насос не включается после запуска' },
  { id: 2, number: 'A-2', title: 'Проверить вентиль', status: 'InProgress', description: 'Нужно проверить вентиль на участке' },
]

function wait() {
  return new Promise((resolve) => setTimeout(resolve, 1000))
}

// Единый формат ответа: тот же, что отдаёт request() для реального API.
function reply(status, data) {
  return { ok: status >= 200 && status < 300, status, data }
}

export async function getTickets() {
  await wait()

  return reply(200, tickets)
}

export async function createTicket(body) {
  await wait()

  // Специальные темы позволяют проверить обработку отказа API в форме.
  const errorStatuses = { 'Ошибка 400': 400, 'Ошибка 500': 500 }
  const status = errorStatuses[body.title?.trim()]
  if (status) {
    return reply(status, { message: `Тестовая ошибка ${status}` })
  }

  const id = tickets.length ? Math.max(...tickets.map((ticket) => ticket.id)) + 1 : 1
  const created = {
    id,
    number: `A-${id}`,
    status: 'New',
    title: body.title,
    description: body.description,
  }

  tickets.push(created)
  return reply(201, created)
}
