import { NetzCars } from "../netzer/NetzCars";
import { NetzStages } from "./NetzStages";

export class NetzStagesPerCar {
  stageIv!: number;
  CarIdf!: number;
  stageIdf!: number;
  resStatus!: string;
  uDate!: Date;
  errDes!: string;
  CarRequest!: string;
  stageDes!: string;

  stageId!: NetzStages[];
  invoiceId!: NetzCars[];
}
