import os
import re

def summarize_projects(base_dir):
    summary = {}
    for item in os.listdir(base_dir):
        item_path = os.path.join(base_dir, item)
        if os.path.isdir(item_path) and item != "slaytlar":
            # Find the main Form file
            cs_files = []
            for root, dirs, files in os.walk(item_path):
                for file in files:
                    if file.endswith('.cs') and not file.endswith('.Designer.cs') and not file == 'Program.cs' and not file == 'AssemblyInfo.cs':
                        cs_files.append(os.path.join(root, file))
            
            topics = set()
            for cs_file in cs_files:
                try:
                    with open(cs_file, 'r', encoding='utf-8') as f:
                        content = f.read()
                        
                        # Look for common WinForms event handlers to guess topic
                        events = re.findall(r'private void (\w+)_(\w+)\(', content)
                        for ctrl, evt in events:
                            if 'button' in ctrl.lower():
                                topics.add('Buton Tıklama')
                            elif 'listbox' in ctrl.lower():
                                topics.add('ListBox İşlemleri')
                            elif 'timer' in ctrl.lower():
                                topics.add('Timer (Zamanlayıcı)')
                            elif 'combobox' in ctrl.lower():
                                topics.add('ComboBox İşlemleri')
                            elif 'radio' in ctrl.lower() or 'check' in ctrl.lower():
                                topics.add('Seçim Kutuları (Radio/Check)')
                            elif 'paint' in evt.lower() or 'mouse' in evt.lower():
                                topics.add('Çizim/Grafik ve Fare Olayları')
                            
                        # Look for specific code keywords
                        if 'Random' in content: topics.add('Rastgele Sayı (Random)')
                        if 'MessageBox.Show' in content: topics.add('Mesaj Kutusu')
                        if 'try' in content and 'catch' in content: topics.add('Hata Yakalama (Try-Catch)')
                        if 'for (' in content or 'while (' in content: topics.add('Döngüler')
                        if 'Graphics' in content or 'Pen ' in content: topics.add('GDI+ Grafik Çizimi')
                        if 'File.' in content or 'StreamReader' in content: topics.add('Dosya İşlemleri')
                        if '.Show()' in content: topics.add('Çoklu Formlar')
                        if '[' in content and ']' in content and 'new ' in content: topics.add('Diziler (Arrays)')
                        if 'switch' in content: topics.add('Switch-Case')
                        if 'if (' in content: topics.add('Koşullu İfadeler (If-Else)')
                        
                except Exception:
                    pass
            
            if topics:
                summary[item] = list(topics)
            else:
                summary[item] = ["Temel Arayüz / Tanımsız"]

    with open('folder_map.txt', 'w', encoding='utf-8') as out:
        for folder, tops in summary.items():
            out.write(f"📁 {folder}:\n  - {', '.join(tops)}\n\n")

if __name__ == "__main__":
    summarize_projects("..")
