interface User {
  id: string,
  userName: string,
  email: string,
  roles: [
    string
  ],
  emalConfirmed: boolean
}

export type { User }