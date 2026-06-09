using System;
using System.Collections.Generic;
using DatabaseIDZ.Models;
using Microsoft.EntityFrameworkCore;

namespace DatabaseIDZ.Data;

public partial class TechServiceContext : DbContext
{
    public TechServiceContext()
    {
    }

    public TechServiceContext(DbContextOptions<TechServiceContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Bill> Bills { get; set; }

    public virtual DbSet<Booking> Bookings { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<ClientEquip> ClientEquips { get; set; }

    public virtual DbSet<Detail> Details { get; set; }

    public virtual DbSet<Manager> Managers { get; set; }

    public virtual DbSet<ProvidedService> ProvidedServices { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<UsedDetail> UsedDetails { get; set; }

    public virtual DbSet<Worker> Workers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql(DatabaseSettings.ConnectionString);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bill>(entity =>
        {
            entity.HasKey(e => e.IdBill).HasName("pk_bill");

            entity.ToTable("bill");

            entity.HasIndex(e => e.IdBill, "bill_pk").IsUnique();

            entity.HasIndex(e => e.IdBooking, "includes_fk");

            entity.Property(e => e.IdBill).HasColumnName("id_bill");
            entity.Property(e => e.DateBill).HasColumnName("date_bill");
            entity.Property(e => e.IdBooking).HasColumnName("id_booking");
            entity.Property(e => e.PayBill)
                .HasColumnType("money")
                .HasColumnName("pay_bill");

            entity.HasOne(d => d.IdBookingNavigation).WithMany(p => p.Bills)
                .HasForeignKey(d => d.IdBooking)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_bill_includes_booking");
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.IdBooking).HasName("pk_booking");

            entity.ToTable("booking");

            entity.HasIndex(e => e.IdBooking, "booking_pk").IsUnique();

            entity.HasIndex(e => e.IdEquip, "included_fk");

            entity.HasIndex(e => e.IdClient, "making_fk");

            entity.HasIndex(e => e.IdManager, "places_fk");

            entity.Property(e => e.IdBooking).HasColumnName("id_booking");
            entity.Property(e => e.BookingCloseDate).HasColumnName("booking_close_date");
            entity.Property(e => e.DateRequest).HasColumnName("date_request");
            entity.Property(e => e.IdClient).HasColumnName("id_client");
            entity.Property(e => e.IdEquip).HasColumnName("id_equip");
            entity.Property(e => e.IdManager).HasColumnName("id_manager");
            entity.Property(e => e.StatusBooking)
                .HasMaxLength(10)
                .HasColumnName("status_booking");

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.IdClient)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_booking_making_client");

            entity.HasOne(d => d.IdEquipNavigation).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.IdEquip)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_booking_included_client_e");

            entity.HasOne(d => d.IdManagerNavigation).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.IdManager)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_booking_places_manager");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.IdClient).HasName("pk_client");

            entity.ToTable("client");

            entity.HasIndex(e => e.IdClient, "client_pk").IsUnique();

            entity.Property(e => e.IdClient).HasColumnName("id_client");
            entity.Property(e => e.FnClient)
                .HasMaxLength(70)
                .HasColumnName("fn_client");
            entity.Property(e => e.NumberClient)
                .HasMaxLength(10)
                .HasColumnName("number_client");
        });

        modelBuilder.Entity<ClientEquip>(entity =>
        {
            entity.HasKey(e => e.IdEquip).HasName("pk_client_equip");

            entity.ToTable("client_equip");

            entity.HasIndex(e => e.IdEquip, "client_equip_pk").IsUnique();

            entity.HasIndex(e => e.IdClient, "has_fk");

            entity.Property(e => e.IdEquip).HasColumnName("id_equip");
            entity.Property(e => e.DescriptionEquip).HasColumnName("description_equip");
            entity.Property(e => e.IdClient).HasColumnName("id_client");
            entity.Property(e => e.NameEquip)
                .HasMaxLength(50)
                .HasColumnName("name_equip");
            entity.Property(e => e.SnEquip)
                .HasMaxLength(30)
                .HasColumnName("sn_equip");

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.ClientEquips)
                .HasForeignKey(d => d.IdClient)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_client_e_has_client");
        });

        modelBuilder.Entity<Detail>(entity =>
        {
            entity.HasKey(e => e.IdDetail).HasName("pk_details");

            entity.ToTable("details");

            entity.HasIndex(e => e.IdDetail, "details_pk").IsUnique();

            entity.Property(e => e.IdDetail).HasColumnName("id_detail");
            entity.Property(e => e.AmountDetail).HasColumnName("amount_detail");
            entity.Property(e => e.NameDetail)
                .HasMaxLength(100)
                .HasColumnName("name_detail");
            entity.Property(e => e.PriceDetail)
                .HasColumnType("money")
                .HasColumnName("price_detail");
        });

        modelBuilder.Entity<Manager>(entity =>
        {
            entity.HasKey(e => e.IdManager).HasName("pk_manager");

            entity.ToTable("manager");

            entity.HasIndex(e => e.IdManager, "manager_pk").IsUnique();

            entity.Property(e => e.IdManager).HasColumnName("id_manager");
            entity.Property(e => e.BirthManager).HasColumnName("birth_manager");
            entity.Property(e => e.FnManaged)
                .HasMaxLength(70)
                .HasColumnName("fn_managed");
            entity.Property(e => e.NumberManaged)
                .HasMaxLength(10)
                .HasColumnName("number_managed");
        });

        modelBuilder.Entity<ProvidedService>(entity =>
        {
            entity.HasKey(e => e.IdProvidedService).HasName("pk_provided_service");

            entity.ToTable("provided_service");

            entity.HasIndex(e => e.IdBooking, "included_in_fk");

            entity.HasIndex(e => e.IdWorker, "provide_fk");

            entity.HasIndex(e => e.IdService, "provide_from_fk");

            entity.HasIndex(e => e.IdProvidedService, "provided_service_pk").IsUnique();

            entity.Property(e => e.IdProvidedService).HasColumnName("id_provided_service");
            entity.Property(e => e.AmountServiceProvided).HasColumnName("amount_service_provided");
            entity.Property(e => e.IdBooking).HasColumnName("id_booking");
            entity.Property(e => e.IdService).HasColumnName("id_service");
            entity.Property(e => e.IdWorker).HasColumnName("id_worker");

            entity.HasOne(d => d.IdBookingNavigation).WithMany(p => p.ProvidedServices)
                .HasForeignKey(d => d.IdBooking)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_provided_included__booking");

            entity.HasOne(d => d.IdServiceNavigation).WithMany(p => p.ProvidedServices)
                .HasForeignKey(d => d.IdService)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_provided_provide_f_service");

            entity.HasOne(d => d.IdWorkerNavigation).WithMany(p => p.ProvidedServices)
                .HasForeignKey(d => d.IdWorker)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_provided_provide_worker");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.IdService).HasName("pk_service");

            entity.ToTable("service");

            entity.HasIndex(e => e.IdService, "service_pk").IsUnique();

            entity.Property(e => e.IdService).HasColumnName("id_service");
            entity.Property(e => e.NameService)
                .HasMaxLength(100)
                .HasColumnName("name_service");
            entity.Property(e => e.PriceService)
                .HasColumnType("money")
                .HasColumnName("price_service");
        });

        modelBuilder.Entity<UsedDetail>(entity =>
        {
            entity.HasKey(e => e.IdUsedDetail).HasName("pk_used_detail");

            entity.ToTable("used_detail");

            entity.HasIndex(e => e.IdDetail, "consists of_FK");

            entity.HasIndex(e => e.IdBooking, "is_in_fk");

            entity.HasIndex(e => e.IdUsedDetail, "used_detail_pk").IsUnique();

            entity.Property(e => e.IdUsedDetail).HasColumnName("id_used_detail");
            entity.Property(e => e.AmountUsedDetail).HasColumnName("amount_used_detail");
            entity.Property(e => e.IdBooking).HasColumnName("id_booking");
            entity.Property(e => e.IdDetail).HasColumnName("id_detail");

            entity.HasOne(d => d.IdBookingNavigation).WithMany(p => p.UsedDetails)
                .HasForeignKey(d => d.IdBooking)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_used_det_is_in_booking");

            entity.HasOne(d => d.IdDetailNavigation).WithMany(p => p.UsedDetails)
                .HasForeignKey(d => d.IdDetail)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_USED_DET_CONSISTS _DETAILS");
        });

        modelBuilder.Entity<Worker>(entity =>
        {
            entity.HasKey(e => e.IdWorker).HasName("pk_worker");

            entity.ToTable("worker");

            entity.HasIndex(e => e.IdWorker, "worker_pk").IsUnique();

            entity.Property(e => e.IdWorker).HasColumnName("id_worker");
            entity.Property(e => e.BirthWorker).HasColumnName("birth_worker");
            entity.Property(e => e.FnWorker)
                .HasMaxLength(70)
                .HasColumnName("fn_worker");
            entity.Property(e => e.NumberWorker)
                .HasMaxLength(10)
                .HasColumnName("number_worker");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
