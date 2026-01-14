<%@ Control Language="C#" AutoEventWireup="true" CodeFile="userMenu.ascx.cs" Inherits="menu_userMenu" %>
<script type="text/javascript" src="/js/jquery1.6.2.min.js"></script>

<aside class="left-sidebar" data-sidebarbg="skin6">
	<div class="scroll-sidebar" data-sidebarbg="skin6">
		<nav class="sidebar-nav">
			<ul id="sidebarnav">
				<li class="sidebar-item"><a class="sidebar-link sidebar-link" href="/bcu/dashboard.aspx"
					aria-expanded="false" id="app1"><i data-feather="grid" class="feather-icon"></i><span
						class="hide-menu">Dashboard</span></a>
				</li>
				<li class="sidebar-item"><a class="sidebar-link has-arrow" href="javascript:void(0)"
					aria-expanded="false" id="app2"><i data-feather="user" class="feather-icon"></i><span
						class="hide-menu">Staff Management</span></a>
					<ul aria-expanded="false" class="collapse  first-level base-level-line">
						<li class="sidebar-item"><a href="/bcu/staffcategoryView.aspx" class="sidebar-link"><span
							class="hide-menu">Staff Categories</span></a>
						</li>
						<li class="sidebar-item"><a href="/bcu/StaffAdd" class="sidebar-link"><span
							class="hide-menu">Register New Staff</span></a>
						</li>
						<li class="sidebar-item"><a href="/bcu/StaffView" class="sidebar-link"><span
							class="hide-menu">View Staff Records</span></a>
						</li>
						<li class="sidebar-item"><a href="/bcu/pschange" class="sidebar-link"><span
							class="hide-menu">Reset Staff Password</span></a>
						</li>
					</ul>
				</li>
				<li class="sidebar-item"><a class="sidebar-link has-arrow" href="javascript:void(0)"
					aria-expanded="false" id="app3"><i data-feather="users" class="feather-icon"></i><span
						class="hide-menu">Patient Management</span></a>
					<ul aria-expanded="false" class="collapse first-level base-level-line">
						<li class="sidebar-item"><a href="/bcu/PatientView.aspx" class="sidebar-link"><span
							class="hide-menu">Patient Records
                          </span></a>
						</li>
						<li class="sidebar-item"><a href="/bcu/PatientVisitationReasonAdd" class="sidebar-link"><span
							class="hide-menu">Consultation Record
                          </span></a>
						</li>
						<%--<li class="sidebar-item"><a href="/bcu/BookAppointView" class="sidebar-link"><span
							class="hide-menu">Booked Appointment Records
                            </span></a>
						</li>--%>
						<li class="sidebar-item"><a href="/bcu/PatientVistRecordView" class="sidebar-link"><span
							class="hide-menu">Patient Vitals
                           </span></a>
						</li>
						<li class="sidebar-item"><a href="/bcu/PatientVaccinationRecord" class="sidebar-link"><span
							class="hide-menu">Patient Immunization
                           </span></a>
						</li>
						<li class="sidebar-item"><a href="/bcu/PatientHistoryView" class="sidebar-link"><span
							class="hide-menu">Patient Medical History
                            </span></a>
						</li>
                        <li class="sidebar-item"><a href="/bcu/BookAppointmentadd" class="sidebar-link"><span
							class="hide-menu">Booking Appointment Record
                            </span></a>
						</li>
					</ul>
				</li>
				<li class="sidebar-item"><a class="sidebar-link has-arrow" href="javascript:void(0)"
					aria-expanded="false" id="app4"><i data-feather="home" class="feather-icon"></i><span
						class="hide-menu">Patient Admission Mgt.</span></a>
					<ul aria-expanded="false" class="collapse  first-level base-level-line">
						<li class="sidebar-item"><a href="/InPatientV/WardCategoryView" class="sidebar-link"><span
							class="hide-menu">Ward Categories
                            </span></a>
						</li>
						<li class="sidebar-item"><a href="/bcu/PatientAdmissionView" class="sidebar-link"><span
							class="hide-menu">Admitted Patients
                            </span></a>
						</li>
						<li class="sidebar-item"><a href="/InPatientV/PatientCollectionView" class="sidebar-link"><span
							class="hide-menu">Patient Item Collection
                            </span></a>
						</li>
					</ul>
				</li>
				<li class="sidebar-item"><a class="sidebar-link has-arrow" href="javascript:void(0)"
					aria-expanded="false" id="app5"><i data-feather="scissors" class="feather-icon"></i><span
						class="hide-menu">Nurse Treatment</span></a>
					<ul aria-expanded="false" class="collapse  first-level base-level-line">
						<li class="sidebar-item"><a href="/bcu/NurseTreatmentView" class="sidebar-link"><span
							class="hide-menu">Nurse Treatment Records
                            </span></a>
						</li>
						<li class="sidebar-item"><a href="/bcu/TreatmentSheetView" class="sidebar-link"><span
							class="hide-menu">Fluid Intake (Drug Chart)
                            </span></a>
						</li>
					</ul>
				</li>
				<li class="sidebar-item"><a class="sidebar-link has-arrow" href="javascript:void(0)"
					aria-expanded="false"><i data-feather="thermometer" class="feather-icon"></i><span
						class="hide-menu">Maternity Mgt.</span></a>
					<ul aria-expanded="false" class="collapse  first-level base-level-line">
						<li class="sidebar-item"><a href="/InPatientV/AntenatalCardFormView" class="sidebar-link"><span
							class="hide-menu">Antenatal Records
                            </span></a>
						</li>
						<li class="sidebar-item"><a href="/InPatientV/ChildDeliveryView" class="sidebar-link"><span
                            class="hide-menu">Patient Child Delivery
                            </span></a>
                        </li>
					</ul>
				</li>
				<li class="sidebar-item"><a class="sidebar-link has-arrow" href="javascript:void(0)"
					aria-expanded="false" id="app6"><i data-feather="truck" class="feather-icon"></i><span
						class="hide-menu">Medical Services</span></a>
					<ul aria-expanded="false" class="collapse  first-level base-level-line">
						<li class="sidebar-item"><a href="/bcu/FluidTypeAdd.aspx" class="sidebar-link"><span
							class="hide-menu">Add Fluid Type</span></a>
						</li>
						<li class="sidebar-item"><a href="/bcu/FluidTypeView.aspx" class="sidebar-link"><span
							class="hide-menu">View Fluid Type Record</span></a>
						</li>
						<li class="sidebar-item"><a href="/bcu/FluidIntakeChartAdd" class="sidebar-link"><span
							class="hide-menu">Add Fluid InTake Record</span></a>
						</li>
                        <li class="sidebar-item"><a href="/bcu/VSObservationAdd.aspx" class="sidebar-link"><span
							class="hide-menu">Add VSObervation Record</span></a>
						</li>
                        <li class="sidebar-item"><a href="/InPatientV/ProcedureView.aspx" class="sidebar-link"><span
							class="hide-menu">Add/View Procedure
                                        </span></a>
						</li>
                        <li class="sidebar-item"><a href="/bcu/OperationPatientVital.aspx" class="sidebar-link"><span
							class="hide-menu">Operation Vitals
                                        </span></a>
						</li>
                        <li class="sidebar-item"><a href="/bcu/OperationNotesPrescription.aspx" class="sidebar-link"><span
							class="hide-menu">Operation Notes Prescription
                                        </span></a>
						</li>
                        <li class="sidebar-item"><a href="/bcu/OperationNoteReport.aspx" class="sidebar-link"><span
							class="hide-menu">Operation Note Report
                                        </span></a>
						</li>
                        <li class="sidebar-item"><a href="/bcu/OperationInPutOutPutTreatment.aspx" class="sidebar-link"><span
							class="hide-menu">Add Operation Input/Output
                                        </span></a>
						</li>
                        <li class="sidebar-item"><a href="/bcu/OperationInOutPutReport.aspx" class="sidebar-link"><span
							class="hide-menu">Operation Input/Output Report
                                        </span></a>
						</li>
                        <li class="sidebar-item"><a href="/bcu/OperationsView.aspx" class="sidebar-link"><span
							class="hide-menu">View Operations Report
                                        </span></a>
						</li>
					</ul>
				</li>

				<li class="sidebar-item"><a class="sidebar-link has-arrow" href="javascript:void(0)"
					aria-expanded="false"><i data-feather="filter" class="feather-icon"></i><span
						class="hide-menu">Laboratory
                                </span></a>
					<ul aria-expanded="false" class="collapse first-level base-level-line">
						<li class="sidebar-item"><a href="/bcu/LabtestRequestView" class="sidebar-link"><span
							class="hide-menu">List of Lab-Test Requests </span></a></li>
                        <li class="sidebar-item"><a href="/bcu/LabSpecimenAdd.aspx" class="sidebar-link"><span
							class="hide-menu">Add Lab Specimen </span></a></li>
                        <li class="sidebar-item"><a href="/bcu/LabSpecimenView.aspx" class="sidebar-link"><span
							class="hide-menu">View Lab Specimen Records </span></a></li>
                        <li class="sidebar-item"><a href="/bcu/LabTestAdd.aspx" class="sidebar-link"><span
							class="hide-menu">Add Lab Test Name </span></a></li>
                        <li class="sidebar-item"><a href="/bcu/LabTestNamesView.aspx" class="sidebar-link"><span
							class="hide-menu">View Lab-Test Names </span></a></li>
                        <li class="sidebar-item"><a href="/bcu/LabCategory.aspx" class="sidebar-link"><span
							class="hide-menu">Add Lab Category </span></a></li>
                        <li class="sidebar-item"><a href="/bcu/labCategoryView.aspx" class="sidebar-link"><span
							class="hide-menu">View Lab Categories </span></a></li>
					</ul>
				</li>

				<li class="sidebar-item"><a class="sidebar-link has-arrow" href="javascript:void(0)"
					aria-expanded="false"><i data-feather="git-pull-request" class="feather-icon"></i><span
						class="hide-menu">Pharmacy</span></a>
					<ul aria-expanded="false" class="collapse first-level base-level-line">
						<li class="sidebar-item"><a href="PrescriptionsPending.aspx" class="sidebar-link"><span
							class="hide-menu">Pending Prescriptions</span></a>
						</li>
						<li class="sidebar-item"><a href="PrescriptionView.aspx" class="sidebar-link"><span
							class="hide-menu">List of Prescriptions</span></a>
						</li>
						
						<li class="sidebar-item"><a href="DrugCategory.aspx" class="sidebar-link"><span
							class="hide-menu">Drug Category</span></a></li>
                        <li class="sidebar-item"><a href="DrugsAdd.aspx" class="sidebar-link"><span
							class="hide-menu">Add New Drug</span></a></li>
                        <li class="sidebar-item"><a href="DrugsView.aspx" class="sidebar-link"><span
							class="hide-menu">View Drug Lists</span></a></li>
                        <li class="sidebar-item"><a href="StockOnHandV.aspx" class="sidebar-link"><span
							class="hide-menu">View Stock on Hand</span></a></li>
                        <li class="sidebar-item"><a href="StockItemListAdd.aspx" class="sidebar-link"><span
							class="hide-menu">Update Stock on Hand</span></a></li>
					</ul>
				</li>
				<li class="sidebar-item"><a class="sidebar-link has-arrow" href="javascript:void(0)"
					aria-expanded="false"><i data-feather="file-text" class="feather-icon"></i><span
						class="hide-menu">Payment & Receipts
                                </span></a>
					<ul aria-expanded="false" class="collapse first-level base-level-line">
						<li class="sidebar-item"><a href="PatientBillStatementDetailsView.aspx" class="sidebar-link"><span
							class="hide-menu">Patient Billing Statement Record </span></a></li>

						<li class="sidebar-item"><a href="SalesReport" class="sidebar-link"><span
							class="hide-menu">Daily/Monthly Income Report </span></a></li>
                        <li class="sidebar-item"><a href="/bcu/PaymentBill.aspx" class="sidebar-link"><span
							class="hide-menu">AddPayment Collection </span></a></li>
                        <li class="sidebar-item"><a href="/bcu/PaymentView.aspx" class="sidebar-link"><span
							class="hide-menu">View Payment collections </span></a></li>
                        <li class="sidebar-item"><a href="/Receipts/ReceiptHistory.aspx" class="sidebar-link"><span
							class="hide-menu">View Receipt History </span></a></li>
                        <li class="sidebar-item"><a href="/Receipts/Receipt.aspx" class="sidebar-link"><span
							class="hide-menu">Print Consultation Receipt </span></a></li>
                        <li class="sidebar-item"><a href="/Receipts/Receipt.aspx" class="sidebar-link"><span
							class="hide-menu">Print Other Payments Receipt </span></a></li>
					</ul>
				</li>
				<li class="sidebar-item"><a class="sidebar-link has-arrow" href="javascript:void(0)"
					aria-expanded="false"><i data-feather="bar-chart-2" class="feather-icon"></i><span
						class="hide-menu">Reports
                                </span></a>
					<ul aria-expanded="false" class="collapse first-level base-level-line">
						<li class="sidebar-item"><a href="/bcu/PatientHistoryView.aspx" class="sidebar-link"><span
							class="hide-menu">Patient Treament History </span></a></li>

						<%--<li class="sidebar-item"><a href="icon-simple-lineicon.html" class="sidebar-link"><span
							class="hide-menu">Patient  Bill Statement </span></a></li>--%>
                        <li class="sidebar-item"><a href="/Receiptsx/PatientBillStatementDetailsReport.aspx" class="sidebar-link"><span
							class="hide-menu">Patient  Bill Statement </span></a></li>
                        <li class="sidebar-item"><a href="/Receiptsx/PatientPaymentReportAHMO.aspx" class="sidebar-link"><span
							class="hide-menu">Patient  Bill Statement- HMO </span></a></li>
                        <li class="sidebar-item"><a href="/AA/PatientFullReportHMO.aspx" class="sidebar-link"><span
							class="hide-menu">Detailed  Bill Statement </span></a></li>
                        <li class="sidebar-item"><a href="/AA/PatientPaymentReportA.aspx" class="sidebar-link"><span
							class="hide-menu">Patient Payment Report </span></a></li>
                        <li class="sidebar-item"><a href="/AA/PatientPaymentReportAHMO.aspx" class="sidebar-link"><span
							class="hide-menu">Patient Payment Report-HMO </span></a></li>
                        <li class="sidebar-item"><a href="/AA/ConsultancyFeeReport.aspx" class="sidebar-link"><span
							class="hide-menu">Consultation Fee Report</span></a></li>
                        <li class="sidebar-item"><a href="/AA/PatientRegistrationFeeReport.aspx" class="sidebar-link"><span
							class="hide-menu">Registration Fee Report </span></a></li>
                        <li class="sidebar-item"><a href="/AA/BillingPaymentonDrugsReport.aspx" class="sidebar-link"><span
							class="hide-menu">Drugs Payments Report </span></a></li>
                        <li class="sidebar-item"><a href="/AA/BillingPaymentonLabTestReport.aspx" class="sidebar-link"><span
							class="hide-menu">Lab Test Payment Report </span></a></li>
                        <li class="sidebar-item"><a href="/AA/VaccinationFeeReport.aspx" class="sidebar-link"><span
							class="hide-menu">Vaccination Fee Report </span></a></li>
                        <li class="sidebar-item"><a href="/AA/PatientVisitationReport.aspx" class="sidebar-link"><span
							class="hide-menu">Patient  Visitation Report </span></a></li>
                        <li class="sidebar-item"><a href="/AA/PatientListReport.aspx" class="sidebar-link"><span
							class="hide-menu">Patient List Report</span></a></li>
                        <li class="sidebar-item"><a href="/AA/PatientDepositsDetailReport.aspx" class="sidebar-link"><span
							class="hide-menu">Patient Deposit Report</span></a></li>
					</ul>
				</li>
				<li class="sidebar-item"><a class="sidebar-link has-arrow" href="javascript:void(0)"
					aria-expanded="false"><i data-feather="link" class="feather-icon"></i><span
						class="hide-menu">HMO
                                </span></a>
					<ul aria-expanded="false" class="collapse first-level base-level-line">
						<li class="sidebar-item"><a href="/HMOStaff/HMoPatientVisitationRecord.aspx" class="sidebar-link"><span
							class="hide-menu">Patient Consultation Bill </span></a></li>

						<li class="sidebar-item"><a href="/HMOStaff/PaymentBill.aspx" class="sidebar-link"><span
							class="hide-menu">Medical Bills </span></a></li>
                        <li class="sidebar-item"><a href="/HMOStaff/PatientListReport.aspx" class="sidebar-link"><span
							class="hide-menu">Patient List Report Record</span></a></li>
                        <li class="sidebar-item"><a href="/HMOStaff/PatientBillStatementDetailsReportHMO.aspx" class="sidebar-link"><span
							class="hide-menu">Patient Bill Statement-HMO </span></a></li>
                        <li class="sidebar-item"><a href="/HMOStaff/PatientPaymentReportAHMO.aspx" class="sidebar-link"><span
							class="hide-menu">Patient Payment Report-HMO </span></a></li>
					</ul>
				</li>
				<li class="sidebar-item"><a class="sidebar-link has-arrow" href="javascript:void(0)"
					aria-expanded="false" id="app13"><i data-feather="settings" class="feather-icon"></i><span
						class="hide-menu">Administration
                         </span></a>
					<ul aria-expanded="false" class="collapse first-level base-level-line">
						<li class="sidebar-item"><a href="/bcu/ServiceChargeListView" class="sidebar-link"><span
							class="hide-menu">Service Charges
                            </span></a>
						</li>

						<li class="sidebar-item"><a href="/bcu/SchemeCatAdd" class="sidebar-link"><span
							class="hide-menu">Corporate Health Schemes
                            </span></a>
						</li>
						<li class="sidebar-item"><a href="/bcu/VaccineView" class="sidebar-link"><span
							class="hide-menu">Vaccines Records
                            </span></a>
						</li>
						<li class="sidebar-item"><a href="/bcu/AuditTrailRecords" class="sidebar-link"><span
							class="hide-menu">Audit Trail Records
                            </span></a>
						</li>
                        <li class="sidebar-item"><a href="/bcu/HMOAdd.aspx" class="sidebar-link"><span
							class="hide-menu">Add HMO
                            </span></a>
						</li>
                        <li class="sidebar-item"><a href="/bcu/HMOView.aspx" class="sidebar-link"><span
							class="hide-menu">View HMO(s) Record
                            </span></a>
						</li><li class="sidebar-item"><a href="/bcu/SchemeCatAdd.aspx" class="sidebar-link"><span
							class="hide-menu">Add/View Scheme
                            </span></a>
						</li><li class="sidebar-item"><a href="/bcu/SupplierAdd.aspx" class="sidebar-link"><span
							class="hide-menu">Add Supplier
                            </span></a>
						</li>
                        <li class="sidebar-item"><a href="/bcu/ViewWard.aspx" class="sidebar-link"><span
							class="hide-menu">View Ward Record
                            </span></a>
						</li><li class="sidebar-item"><a href="/bcu/pschange.aspx" class="sidebar-link"><span
							class="hide-menu">Reset User Password
                            </span></a>
						</li><li class="sidebar-item"><a href="/bcu/ConsultationFeeAdd.aspx" class="sidebar-link"><span
							class="hide-menu">Add Consultation Fee
                            </span></a>
						</li><li class="sidebar-item"><a href="/bcu/ConsultationFeesView.aspx" class="sidebar-link"><span
							class="hide-menu">View Consultation Fees
                            </span></a>
						</li><li class="sidebar-item"><a href="/bcu/ServiceChargeListView.aspx" class="sidebar-link"><span
							class="hide-menu">View Service Charge List
                            </span></a>
						</li>
					</ul>
				</li>
			</ul>
		</nav>
	</div>
</aside>
