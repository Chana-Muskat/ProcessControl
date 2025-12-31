import { StatusIv } from "../StatusIv";

export class NetzCars {
  carId!: number;
  partNum!: string;
  carNum!: string;
  employeeNum!: string;
  netzTrxNum!: string;
  startDate!: Date;
  statusIvIdf!: number;
  statusDescription!: string;

  statusIvId!: StatusIv[];

  /** שדה עזר ל-UI */
  rowClass?: string;
}
