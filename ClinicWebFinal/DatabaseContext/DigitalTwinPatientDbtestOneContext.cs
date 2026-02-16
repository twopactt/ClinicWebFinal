using System;
using System.Collections.Generic;
using ClinicWebFinal.fModels;
using Microsoft.EntityFrameworkCore;

namespace ClinicWebFinal.DatabaseContext;

public partial class DigitalTwinPatientDbtestOneContext : DbContext
{
    public DigitalTwinPatientDbtestOneContext()
    {
    }

    public DigitalTwinPatientDbtestOneContext(DbContextOptions<DigitalTwinPatientDbtestOneContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Address> Addresses { get; set; }

    public virtual DbSet<BloodType> BloodTypes { get; set; }

    public virtual DbSet<Consultaion> Consultaions { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Diagnosis> Diagnoses { get; set; }

    public virtual DbSet<DiagnosisCategory> DiagnosisCategories { get; set; }

    public virtual DbSet<DiagnosisStatus> DiagnosisStatuses { get; set; }

    public virtual DbSet<Doctor> Doctors { get; set; }

    public virtual DbSet<DoseUnit> DoseUnits { get; set; }

    public virtual DbSet<Frequence> Frequences { get; set; }

    public virtual DbSet<Gender> Genders { get; set; }

    public virtual DbSet<HealthMetric> HealthMetrics { get; set; }

    public virtual DbSet<Instruction> Instructions { get; set; }

    public virtual DbSet<MedicalCard> MedicalCards { get; set; }

    public virtual DbSet<Medication> Medications { get; set; }

    public virtual DbSet<MetricType> MetricTypes { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Patient> Patients { get; set; }

    public virtual DbSet<PatientCompaint> PatientCompaints { get; set; }

    public virtual DbSet<PatientHistory> PatientHistories { get; set; }

    public virtual DbSet<Prescription> Prescriptions { get; set; }

    public virtual DbSet<PrescriptionArchive> PrescriptionArchives { get; set; }

    public virtual DbSet<PrescriptionStatus> PrescriptionStatuses { get; set; }

    public virtual DbSet<Severity> Severities { get; set; }

    public virtual DbSet<Specialization> Specializations { get; set; }

    public virtual DbSet<Symptom> Symptoms { get; set; }

    public virtual DbSet<SymptomCategory> SymptomCategories { get; set; }

    public virtual DbSet<UnitOfMetricType> UnitOfMetricTypes { get; set; }

    public virtual DbSet<ViewDangerMetric> ViewDangerMetrics { get; set; }

    public virtual DbSet<ViewMetric> ViewMetrics { get; set; }

    public virtual DbSet<WellnessJournal> WellnessJournals { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-KSRNQI5;Initial Catalog=DigitalTwinPatientDBTestOne;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Address>(entity =>
        {
            entity.ToTable("Address");

            entity.Property(e => e.Building).HasMaxLength(10);
            entity.Property(e => e.City).HasMaxLength(50);
            entity.Property(e => e.Street).HasMaxLength(50);
        });

        modelBuilder.Entity<BloodType>(entity =>
        {
            entity.ToTable("BloodType");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Consultaion>(entity =>
        {
            entity.ToTable("Consultaion");

            entity.Property(e => e.DateConsultation).HasColumnType("datetime");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Consultaions)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Consultaion_Doctor");

            entity.HasOne(d => d.Patient).WithMany(p => p.Consultaions)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Consultaion_Patient");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("Department");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Diagnosis>(entity =>
        {
            entity.ToTable("Diagnosis");

            entity.Property(e => e.CodeMkb)
                .HasMaxLength(7)
                .HasColumnName("CodeMKB");
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.DiagnosisCategory).WithMany(p => p.Diagnoses)
                .HasForeignKey(d => d.DiagnosisCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Diagnosis_DiagnosisCategory");
        });

        modelBuilder.Entity<DiagnosisCategory>(entity =>
        {
            entity.ToTable("DiagnosisCategory");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<DiagnosisStatus>(entity =>
        {
            entity.ToTable("DiagnosisStatus");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.ToTable("Doctor");

            entity.HasIndex(e => e.Id, "IX_Doctor_Id");

            entity.HasIndex(e => e.Login, "IX_Doctor_Login");

            entity.HasIndex(e => e.Password, "IX_Doctor_Password");

            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Login).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Patronymic).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Surname).HasMaxLength(50);

            entity.HasOne(d => d.Department).WithMany(p => p.Doctors)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Doctor_Department");

            entity.HasOne(d => d.Specialization).WithMany(p => p.Doctors)
                .HasForeignKey(d => d.SpecializationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Doctor_Specialization");
        });

        modelBuilder.Entity<DoseUnit>(entity =>
        {
            entity.ToTable("DoseUnit");

            entity.Property(e => e.Name).HasMaxLength(20);
        });

        modelBuilder.Entity<Frequence>(entity =>
        {
            entity.ToTable("Frequence");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Gender>(entity =>
        {
            entity.ToTable("Gender");

            entity.Property(e => e.Name).HasMaxLength(7);
        });

        modelBuilder.Entity<HealthMetric>(entity =>
        {
            entity.ToTable("HealthMetric");

            entity.HasIndex(e => new { e.MetricTypeId, e.MeasuredDate }, "IX_HealthMetric_MetricTypeId_MeasuredAt");

            entity.HasIndex(e => new { e.PatientId, e.MeasuredDate }, "IX_HealthMetric_PatientId_MeasuredAt");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.MeasuredDate).HasColumnType("datetime");
            entity.Property(e => e.Value).HasColumnType("decimal(10, 5)");

            entity.HasOne(d => d.MetricType).WithMany(p => p.HealthMetrics)
                .HasForeignKey(d => d.MetricTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HealthMetric_MetricType");

            entity.HasOne(d => d.Patient).WithMany(p => p.HealthMetrics)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HealthMetric_Patient");
        });

        modelBuilder.Entity<Instruction>(entity =>
        {
            entity.ToTable("Instruction");

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<MedicalCard>(entity =>
        {
            entity.ToTable("MedicalCard");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.Weight).HasColumnType("decimal(10, 5)");

            entity.HasOne(d => d.BloodType).WithMany(p => p.MedicalCards)
                .HasForeignKey(d => d.BloodTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MedicalCard_BloodType");

            entity.HasOne(d => d.Patient).WithMany(p => p.MedicalCards)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MedicalCard_Patient");
        });

        modelBuilder.Entity<Medication>(entity =>
        {
            entity.ToTable("Medication");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<MetricType>(entity =>
        {
            entity.ToTable("MetricType");

            entity.Property(e => e.MaxValue).HasColumnType("decimal(10, 5)");
            entity.Property(e => e.MinValue).HasColumnType("decimal(10, 5)");
            entity.Property(e => e.Name).HasMaxLength(50);

            entity.HasOne(d => d.UnitOfMetricType).WithMany(p => p.MetricTypes)
                .HasForeignKey(d => d.UnitOfMetricTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MetricType_UnitOfMetricType");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("Notification");

            entity.Property(e => e.Name).HasMaxLength(50);

            entity.HasOne(d => d.Doctor).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.DoctorId)
                .HasConstraintName("FK_Notification_Doctor");

            entity.HasOne(d => d.Patient).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.PatientId)
                .HasConstraintName("FK_Notification_Patient");
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.ToTable("Patient");

            entity.HasIndex(e => e.Id, "IX_Patient_Id");

            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(30);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Patronymic).HasMaxLength(30);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Surname).HasMaxLength(30);

            entity.HasOne(d => d.Address).WithMany(p => p.Patients)
                .HasForeignKey(d => d.AddressId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Patient_Address");

            entity.HasOne(d => d.Gender).WithMany(p => p.Patients)
                .HasForeignKey(d => d.GenderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Patient_Gender");
        });

        modelBuilder.Entity<PatientCompaint>(entity =>
        {
            entity.ToTable("PatientCompaint");

            entity.HasOne(d => d.Patient).WithMany(p => p.PatientCompaints)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PatientCompaint_Patient");

            entity.HasOne(d => d.Severity).WithMany(p => p.PatientCompaints)
                .HasForeignKey(d => d.SeverityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PatientCompaint_Severity");

            entity.HasOne(d => d.Symptom).WithMany(p => p.PatientCompaints)
                .HasForeignKey(d => d.SymptomId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PatientCompaint_Symptom");
        });

        modelBuilder.Entity<PatientHistory>(entity =>
        {
            entity.ToTable("PatientHistory");

            entity.HasOne(d => d.Diagnosis).WithMany(p => p.PatientHistories)
                .HasForeignKey(d => d.DiagnosisId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PatientHistory_Diagnosis");

            entity.HasOne(d => d.DiagnosisStatus).WithMany(p => p.PatientHistories)
                .HasForeignKey(d => d.DiagnosisStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PatientHistory_DiagnosisStatus");

            entity.HasOne(d => d.Patient).WithMany(p => p.PatientHistories)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PatientHistory_Patient");
        });

        modelBuilder.Entity<Prescription>(entity =>
        {
            entity.ToTable("Prescription", tb => tb.HasTrigger("trg_updateArchive"));

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Prescriptions)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Prescription_Doctor");

            entity.HasOne(d => d.DoseUnit).WithMany(p => p.Prescriptions)
                .HasForeignKey(d => d.DoseUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Prescription_DoseUnit");

            entity.HasOne(d => d.Frequence).WithMany(p => p.Prescriptions)
                .HasForeignKey(d => d.FrequenceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Prescription_Frequence");

            entity.HasOne(d => d.Instruction).WithMany(p => p.Prescriptions)
                .HasForeignKey(d => d.InstructionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Prescription_Instruction");

            entity.HasOne(d => d.Medication).WithMany(p => p.Prescriptions)
                .HasForeignKey(d => d.MedicationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Prescription_Medication");

            entity.HasOne(d => d.Patient).WithMany(p => p.Prescriptions)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Prescription_Patient");

            entity.HasOne(d => d.PrescriptionStatus).WithMany(p => p.Prescriptions)
                .HasForeignKey(d => d.PrescriptionStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Prescription_PrescriptionStatus");
        });

        modelBuilder.Entity<PrescriptionArchive>(entity =>
        {
            entity.ToTable("PrescriptionArchive");

            entity.HasOne(d => d.Medication).WithMany(p => p.PrescriptionArchives)
                .HasForeignKey(d => d.MedicationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PrescriptionArchive_Medication");

            entity.HasOne(d => d.Patient).WithMany(p => p.PrescriptionArchives)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PrescriptionArchive_Patient");
        });

        modelBuilder.Entity<PrescriptionStatus>(entity =>
        {
            entity.ToTable("PrescriptionStatus");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Severity>(entity =>
        {
            entity.ToTable("Severity");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Specialization>(entity =>
        {
            entity.ToTable("Specialization");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Symptom>(entity =>
        {
            entity.ToTable("Symptom");

            entity.Property(e => e.Name).HasMaxLength(50);

            entity.HasOne(d => d.SymptomCategory).WithMany(p => p.Symptoms)
                .HasForeignKey(d => d.SymptomCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Symptom_SymptomCategory");
        });

        modelBuilder.Entity<SymptomCategory>(entity =>
        {
            entity.ToTable("SymptomCategory");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<UnitOfMetricType>(entity =>
        {
            entity.ToTable("UnitOfMetricType");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<ViewDangerMetric>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("View_DangerMetric");

            entity.Property(e => e.ЕдИзмерения)
                .HasMaxLength(50)
                .HasColumnName("Ед измерения");
            entity.Property(e => e.Значение).HasColumnType("decimal(10, 5)");
            entity.Property(e => e.Имя).HasMaxLength(30);
            entity.Property(e => e.МаксЗначение)
                .HasColumnType("decimal(10, 5)")
                .HasColumnName("Макс. значение");
            entity.Property(e => e.МинЗначние)
                .HasColumnType("decimal(10, 5)")
                .HasColumnName("Мин. значние");
            entity.Property(e => e.Отчество).HasMaxLength(30);
            entity.Property(e => e.ТипИзмерения)
                .HasMaxLength(50)
                .HasColumnName("Тип измерения");
            entity.Property(e => e.Фамилия).HasMaxLength(30);
        });

        modelBuilder.Entity<ViewMetric>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("View_Metric");

            entity.Property(e => e.Вес).HasColumnType("decimal(10, 5)");
            entity.Property(e => e.ГруппаКрови)
                .HasMaxLength(50)
                .HasColumnName("Группа крови");
            entity.Property(e => e.ДатаИзмерения)
                .HasColumnType("datetime")
                .HasColumnName("Дата измерения");
            entity.Property(e => e.ДеньРождения).HasColumnName("День рождения");
            entity.Property(e => e.ЕдИзмерения)
                .HasMaxLength(50)
                .HasColumnName("Ед. измерения");
            entity.Property(e => e.Значение).HasColumnType("decimal(10, 5)");
            entity.Property(e => e.Имя).HasMaxLength(30);
            entity.Property(e => e.МаксЗначение)
                .HasColumnType("decimal(10, 5)")
                .HasColumnName("Макс. значение");
            entity.Property(e => e.МинЗначение)
                .HasColumnType("decimal(10, 5)")
                .HasColumnName("Мин. значение");
            entity.Property(e => e.Отчество).HasMaxLength(30);
            entity.Property(e => e.ТипИзмерения)
                .HasMaxLength(50)
                .HasColumnName("Тип измерения");
            entity.Property(e => e.Фамилия).HasMaxLength(30);
        });

        modelBuilder.Entity<WellnessJournal>(entity =>
        {
            entity.ToTable("WellnessJournal");

            entity.HasOne(d => d.Patient).WithMany(p => p.WellnessJournals)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WellnessJournal_Patient");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
