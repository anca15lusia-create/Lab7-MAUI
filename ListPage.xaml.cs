using System.Globalization;
using SQLite;
using CampeanAncaLusiaLab7.Data;
using CampeanAncaLusiaLab7.Models;

namespace CampeanAncaLusiaLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    private readonly ShoppingListDatabase database;

    public ListPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value)
            && value is ShopList slist)
        {
            BindingContext = new ShopList
            {
                ID = slist.ID,
                Description = slist.Description,
                Date = slist.Date,
                Budget = slist.Budget
            };
        }
        else
        {
            BindingContext = new ShopList();
        }
    }

    private async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync(
                "Date incomplete",
                "Introduceți descrierea listei de cumpărături.",
                "OK");

            return;
        }

        string budgetText = (budgetEntry.Text ?? string.Empty)
            .Trim()
            .Replace(',', '.');

        bool validBudget = decimal.TryParse(
            budgetText,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out decimal budget);

        if (!validBudget || budget <= 0)
        {
            await DisplayAlertAsync(
                "Buget invalid",
                "Introduceți un buget mai mare decât zero.",
                "OK");

            return;
        }

        slist.Budget = budget;
        slist.Date = DateTime.Now;

        try
        {
            await database.SaveShopListAsync(slist);
        }
        catch (SQLiteException ex)
            when (ex.Result == SQLite3.Result.Constraint)
        {
            await DisplayAlertAsync(
                "Eroare",
                "Există deja o listă cu această descriere.",
                "OK");

            return;
        }

        await Shell.Current.GoToAsync("..");
    }

    private async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync(
                "Confirmare",
                $"Ștergeți lista „{slist.Description}”?",
                "Da",
                "Nu");

            if (!confirm)
                return;

            await database.DeleteShopListAsync(slist);
        }

        await Shell.Current.GoToAsync("..");
    }
}