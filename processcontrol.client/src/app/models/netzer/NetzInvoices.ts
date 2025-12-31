import { StatusIv } from "../StatusIv";

export class NetzInvoices {
  invoiceId!: number;
  supNum!: string;
  invoiceNum!: string;
  startDate!: Date;
  statusIvIdf!: number;
  statusDescription!: string;

  statusIvId!: StatusIv[];

  /** שדה עזר ל-UI */
  rowClass?: string;
}

