using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using VRMArchive.Models;

namespace VRMArchive.ViewModels
{
    class MainWindowViewModel
    {
        public ObservableCollection<CharacterModel> Characters { get; set; }
        public ObservableCollection<VrmFileModel> SelectedVrmFiles { get; set; }
        public CharacterModel _selectedCharacter { get; set; }
        public CharacterModel SelectedCharacter
        {
            get => _selectedCharacter;
            set
            {
                if (_selectedCharacter != value)
                {
                    _selectedCharacter = value;

                    // 中央カラムのVRM一覧を更新
                    SelectedVrmFiles.Clear();
                    if (_selectedCharacter?.VrmFiles != null)
                    {
                        foreach (var vrm in _selectedCharacter.VrmFiles)
                            SelectedVrmFiles.Add(vrm);
                    }
                }
            }
        }
        public MainWindowViewModel()
        {
            SelectedVrmFiles = new ObservableCollection<VrmFileModel>();

            var Avrm = new VrmFileModel { FileName = "Character1.vrm", Description = "最初に作成" };
            var Avrm2 = new VrmFileModel { FileName = "Character2.vrm", Description = "髪色変更" };
            var Bvrm = new VrmFileModel { FileName = "Character3.vrm", Description = "最初に作成" };
            var Bvrm2 = new VrmFileModel { FileName = "Character4.vrm", Description = "目の色変更" };
            var Bvrm3 = new VrmFileModel { FileName = "Character5.vrm", Description = "服装追加" };

            var CharacterA = new CharacterModel { Name = "Character1", VrmFiles = new ObservableCollection<VrmFileModel> { Avrm, Avrm2 } };
            var CharacterB = new CharacterModel { Name = "Character2", VrmFiles = new ObservableCollection<VrmFileModel> { Bvrm, Bvrm2, Bvrm3 } };

            Characters = new ObservableCollection<CharacterModel> { CharacterA, CharacterB };
        }
    }
}
