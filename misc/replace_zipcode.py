
path = "./KEN_ALL.CSV"

path_w = 'a.csv'

with open(path_w, mode='w') as fw:
    with open(path, encoding="utf-8") as fo:
        for s_line in fo:
            
            s_line = s_line.replace('"', '')
            fw.write(","+s_line)
