export enum ServiceType {
  Grooming = 0,
  Veterinary = 1,
  Walking = 2,
  Daycare = 3
}

export enum BookingStatus {
  Pending = 0,
  Confirmed = 1,
  InProgress = 2,
  Completed = 3,
  Rejected = 4,
  Cancelled = 5
}

export interface Pet {
  id?: number;
  name: string;
  species: string;
  breed: string;
  age: number;
  specialRequirements: string;
  hasVaccinationRecord: boolean;
  ownerId: string;
  vaccinationRecordUrl?: string;
}

export interface ServiceBooking {
  id?: number;
  type: ServiceType;
  bookingDate: string;
  endTime: string;
  isHomeVisit: boolean;
  price: number;
  notes: string;
  city: string;
  address: string;
  latitude: number;
  longitude: number;
  promotionCode?: string;
  petId: number;
  ownerId: string;
  providerId: string;
  status?: BookingStatus;
  finalPrice?: number;
  paymentStatus?: string;
}

export interface ProviderSchedule {
  id?: number;
  dayOfWeek: number;
  startTime: string;
  endTime: string;
  providerId: string;
  providerName?: string;
}

export interface Promotion {
  id?: number;
  code: string;
  discountPercentage: number;
  city?: string;
  startDate: string;
  endDate: string;
  isActive: boolean;
}

export interface Payment {
  id?: number;
  amount: number;
  paymentMethod: string;
  serviceBookingId: number;
}
