import PyPDF2

def extract_pdf(filepath):
    print(f"Extracting {filepath}")
    with open('slayt11_text.txt', 'w', encoding='utf-8') as outfile:
        try:
            with open(filepath, 'rb') as file:
                reader = PyPDF2.PdfReader(file)
                for i in range(len(reader.pages)):
                    text = reader.pages[i].extract_text()
                    if text:
                        # Clean up headers
                        lines = text.split('\n')
                        clean_lines = [l for l in lines if not l.strip().startswith('GÖRSEL') and not l.strip().startswith('Dr. ASLI')]
                        outfile.write('\n'.join(clean_lines))
                        outfile.write('\n\n--- Page Break ---\n\n')
        except Exception as e:
            outfile.write(f"Error: {e}\n")

if __name__ == "__main__":
    extract_pdf("MBBP 1208-Görsel Programlama-11.pdf")
