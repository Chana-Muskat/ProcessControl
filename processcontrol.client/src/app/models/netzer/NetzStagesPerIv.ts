import { NetzInvoices } from "../netzer/NetzInvoices";
import { NetzStages } from "./NetzStages";

export class NetzStagesPerIv {
  stageIv!: number;
  invoiceIdf!: number;
  stageIdf!: number;
  resStatus!: string;
  uDate!: Date;
  errDes!: string;
  ivRequest!: string;
  stageDes!: string;

  stageId!: NetzStages[];
  invoiceId!: NetzInvoices[];
}
