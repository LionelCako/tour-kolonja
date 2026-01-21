export interface DriverDTO {
  driver: Driver
}

export interface Driver {
  id: number
  firstName: string
  lastName: string
  email: string
  contactNumber: string
  userId: number
  driverSchedules: Schedule[]
}

export interface ScheduleListDTO {
  transportationId: number,
  schedules: Schedule[]
}

export interface Schedule {
  departureTime: Date
  arrivalTime: Date
  dayOfWeek: number
  startLocation: string
  endLocation: string
}
