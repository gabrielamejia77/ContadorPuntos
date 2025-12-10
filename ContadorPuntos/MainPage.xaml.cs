using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using System.ComponentModel;
using System.Threading.Tasks;


namespace ContadorPuntos;


public partial class MainPage : ContentPage, INotifyPropertyChanged
{
    const string KeyTeamAName = "teamA_name";
    const string KeyTeamBName = "teamB_name";
    const string KeyTeamAScore = "teamA_score";
    const string KeyTeamBScore = "teamB_score";


    int teamAScore;
    int teamBScore;
    string teamAName = "Equipo A";
    string teamBName = "Equipo B";


    public event PropertyChangedEventHandler PropertyChanged;


    public int TeamAScore
    {
        get => teamAScore;
        set { teamAScore = value; OnPropertyChanged(nameof(TeamAScore)); }
    }


    public int TeamBScore
    {
        get => teamBScore;
        set { teamBScore = value; OnPropertyChanged(nameof(TeamBScore)); }
    }


    public string TeamAName
    {
        get => teamAName;
        set { teamAName = value; OnPropertyChanged(nameof(TeamAName)); }
    }


    public string TeamBName
    {
        get => teamBName;
        set { teamBName = value; OnPropertyChanged(nameof(TeamBName)); }
    }


    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;
        LoadPreferences();
    }


    void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));


    void LoadPreferences()
    {
        TeamAScore = Preferences.Get(KeyTeamAScore, 0);
    }
}