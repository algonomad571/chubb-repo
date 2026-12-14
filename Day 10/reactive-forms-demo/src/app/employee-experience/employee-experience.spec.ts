import { ComponentFixture, TestBed } from '@angular/core/testing';
import { EmployeeExperience } from './employee-experience';

describe('EmployeeExperience', () => {
  let component: EmployeeExperience;
  let fixture: ComponentFixture<EmployeeExperience>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmployeeExperience],
    }).compileComponents();

    fixture = TestBed.createComponent(EmployeeExperience);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
