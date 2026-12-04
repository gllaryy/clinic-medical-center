namespace Clinic;

// Опис поля: тип = text, textarea, date, datetime, number, choice, fk
public record Col(string Name, string Label, string Type, bool Req,
                  string? FkTable = null, string? FkExpr = null,
                  Dictionary<string, string>? Choices = null);
public record TableDef(string Title, Col[] Cols);

public static class Schema
{
    public static readonly Dictionary<string, string> Status = new()
    {
        ["planned"] = "Заплановано", ["done"] = "Проведено", ["cancelled"] = "Скасовано"
    };

    public static readonly Dictionary<string, TableDef> Tables = new()
    {
        ["patients"] = new("Пацієнти", [
            new("full_name", "ПІБ", "text", true),
            new("birth_date", "Дата народження", "date", true),
            new("phone", "Телефон", "text", false),
            new("email", "Email", "text", false)]),
        ["doctors"] = new("Лікарі", [
            new("full_name", "ПІБ", "text", true),
            new("specialty", "Спеціальність", "text", true),
            new("phone", "Телефон", "text", false),
            new("department_id", "Відділення", "fk", true, "departments", "name")]),
        ["departments"] = new("Відділення", [
            new("name", "Назва", "text", true)]),
        ["appointments"] = new("Прийоми", [
            new("patient_id", "Пацієнт", "fk", true, "patients", "full_name"),
            new("doctor_id", "Лікар", "fk", true, "doctors", "full_name"),
            new("visit_at", "Дата і час", "datetime", true),
            new("status", "Статус", "choice", true, Choices: Status),
            new("diagnosis_id", "Діагноз", "fk", false, "diagnoses", "code || ' ' || name"),
            new("notes", "Нотатки", "textarea", false)]),
        ["diagnoses"] = new("Діагнози", [
            new("code", "Код", "text", true),
            new("name", "Назва", "text", true)]),
        ["medicines"] = new("Препарати", [
            new("name", "Назва", "text", true),
            new("form", "Форма випуску", "text", false)]),
        ["prescriptions"] = new("Призначення", [
            new("appointment_id", "Прийом", "fk", true, "appointments",
                "id || ' — ' || to_char(visit_at, 'DD.MM.YYYY HH24:MI')"),
            new("medicine_id", "Препарат", "fk", true, "medicines", "name"),
            new("dosage", "Дозування", "text", true),
            new("days", "Днів", "number", true)]),
    };
}
