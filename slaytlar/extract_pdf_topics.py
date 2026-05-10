import os
import PyPDF2

def extract_pdf_info(directory):
    pdf_files = [f for f in os.listdir(directory) if f.endswith('.pdf') and f.startswith('MBBP')]
    pdf_files.sort()
    
    with open('all_text.txt', 'w', encoding='utf-8') as outfile:
        for filename in pdf_files:
            filepath = os.path.join(directory, filename)
            outfile.write(f"\n\n{'='*20}\n--- {filename} ---\n{'='*20}\n")
            try:
                with open(filepath, 'rb') as file:
                    reader = PyPDF2.PdfReader(file)
                    # Extract up to 6 pages to ensure we get topics
                    for i in range(min(6, len(reader.pages))):
                        text = reader.pages[i].extract_text()
                        if text:
                            # Filter out standard headers
                            lines = text.split('\n')
                            clean_lines = [l for l in lines if not l.strip().startswith('GRSEL') and not l.strip().startswith('Dr. ASLI')]
                            outfile.write('\n'.join(clean_lines))
                            outfile.write('\n')
            except Exception as e:
                outfile.write(f"Error: {e}\n")

if __name__ == "__main__":
    extract_pdf_info(".")
