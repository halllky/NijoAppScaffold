import html
W,H=990,680
FG='light-dark(#0b0b0b, #e4e4e4)'; SUB='light-dark(#52514e, #a7a7a4)'; LINE='light-dark(#898781, #7b7974)'
BG='light-dark(#ffffff, #121212)'; GRP='light-dark(#f0efec, #21201e)'
# kind: group, box, cyl
V=[
 ('browser','box',330,10,300,40,['利用者のブラウザ']),
 ('srvA','group',10,90,660,440,['サーバーA（WebApi のプロセス）']),
 ('jobA','group3',220,120,430,250,['ジョブのスレッド']),
 ('execA','group2',410,150,220,210,['ジョブの実行','待機中のジョブを取り出して実行する']),
 ('srvB','group',700,90,270,200,['サーバーB（サーバーAと同じ構成）']),
 ('webA','box',30,140,160,60,['Web のスレッド','画面からのリクエストを処理']),
 ('regA','box',240,155,150,70,['定期実行のジョブの登録','予定の時刻が来たら登録する']),
 ('cln','box',425,212,190,80,['ジョブの例：クリーンアップ','保存期間を過ぎた記録と','スプールフォルダ、残った','作業フォルダを削除']),
 ('body','box',425,302,190,45,['ジョブの本体（業務処理）']),
 ('folderA','cyl',460,425,150,70,['作業フォルダ','ジョブの実行中だけ使う']),
 ('webB','box',715,130,115,50,['Web のスレッド']),
 ('jobB','box',845,130,110,50,['ジョブのスレッド']),
 ('folderB','cyl',775,200,120,70,['作業フォルダ']),
 ('spool','cyl',700,415,230,105,['スプールフォルダ','置き場所は、複数台なら','共有ストレージ（NAS など）','ジョブの記録と同じ期間残す']),
 ('db','cyl',30,590,930,70,['DB','テーブル「ジョブ」']),
]
# edges: id, src, tgt, points (absolute, incl. start & end), label lines, label pos
E=[
 ('e1','browser','webA',[(480,50),(480,70),(110,70),(110,140)],['画面の操作（どのサーバーが受けるかは決まらない）'],(295,70)),
 ('e2','browser','webB',[(480,70),(772,70),(772,130)],[],None),
 ('e3','webA','db',[(80,200),(80,590)],['ジョブを登録'],(80,400)),
 ('e4','regA','db',[(280,225),(280,590)],['定期実行のジョブを登録'],(280,460)),
 ('e5','execA','db',[(420,360),(420,590)],['取り出し・結果の記録'],(420,555)),
 ('e6','body','folderA',[(535,347),(535,425)],['一時ファイル'],(535,392)),
 ('e7','body','spool',[(615,325),(645,325),(645,485),(700,485)],['ダウンロード','するファイル'],(645,405)),
 ('e8','webA','spool',[(190,155),(200,155),(200,112),(690,112),(690,450),(700,450)],['ファイルの一覧・ダウンロード'],(440,112)),
 ('e9','srvB','spool',[(815,290),(815,420)],[],None),
 ('e10','srvB','db',[(950,290),(950,590)],[],None),
]
vid={v[0]:v for v in V}
LH=15
def text(cx,cy,lines,first_bold=False,anchor='middle'):
    out=[];n=len(lines);y0=cy-(n-1)*LH/2+4
    for i,l in enumerate(lines):
        col=FG if i==0 else SUB; fs=12 if i==0 else 11
        out.append(f'<text x="{cx}" y="{y0+i*LH}" text-anchor="{anchor}" font-size="{fs}" style="fill: {col}">{html.escape(l)}</text>')
    return out
svg=[f'<rect width="{W}" height="{H}" style="fill: {BG}"/>',
 '<defs><marker id="a" viewBox="0 0 10 10" refX="10" refY="5" markerWidth="8" markerHeight="8" orient="auto"><path d="M0,0 L10,5 L0,10 z" style="fill: '+LINE+'"/></marker></defs>']
for id,k,x,y,w,h,lines in V:
    if k=='group':
        svg.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="8" style="fill: {GRP}"/>')
        svg+=text(x+10,y+14,lines,anchor='start')
    elif k=='group3':
        svg.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="8" style="fill: light-dark(#e4e2dd, #2c2b28)"/>')
        svg+=text(x+10,y+14,lines,anchor='start')
    elif k=='group2':
        svg.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="8" style="fill: {BG}; stroke: {LINE}; stroke-dasharray: 4 3"/>')
        svg+=text(x+w/2,y+8+LH,lines)
    elif k=='box':
        svg.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="6" style="fill: {BG}; stroke: {LINE};"/>')
        svg+=text(x+w/2,y+h/2,lines)
    elif k=='cyl':
        e=10
        svg.append(f'<path d="M{x},{y+e} A{w/2},{e} 0 0 1 {x+w},{y+e} L{x+w},{y+h-e} A{w/2},{e} 0 0 1 {x},{y+h-e} Z" style="fill: {BG}; stroke: {LINE};"/>')
        svg.append(f'<path d="M{x},{y+e} A{w/2},{e} 0 0 0 {x+w},{y+e}" style="fill: none; stroke: {LINE};"/>')
        svg+=text(x+w/2,y+h/2+e/2,lines)
for id,s,t,pts,lab,pos in E:
    p=' '.join(f'{a},{b}' for a,b in pts)
    svg.append(f'<polyline points="{p}" style="fill: none; stroke: {LINE}" marker-end="url(#a)"/>')
for id,s,t,pts,lab,pos in E:
    if lab:
        wmax=max(len(l) for l in lab)*11+8; hh=len(lab)*LH+2
        svg.append(f'<rect x="{pos[0]-wmax/2}" y="{pos[1]-hh/2}" width="{wmax}" height="{hh}" style="fill: {BG}"/>')
        for i,l in enumerate(lab):
            yy=pos[1]-(len(lab)-1)*LH/2+4+i*LH
            svg.append(f'<text x="{pos[0]}" y="{yy}" text-anchor="middle" font-size="11" style="fill: {SUB}">{html.escape(l)}</text>')
# mxGraph
def esc(s): return html.escape(s,quote=True)
cells=['<mxCell id="0"/>','<mxCell id="1" parent="0"/>']
base='whiteSpace=wrap;html=1;fontColor=#0b0b0b;fontFamily=Helvetica;fontSize=12;'
for id,k,x,y,w,h,lines in V:
    val=lines[0]+''.join('<br><font style="font-size:11px;color:#52514e">'+l+'</font>' for l in lines[1:])
    st={'group':'rounded=1;arcSize=4;fillColor=#f0efec;strokeColor=none;verticalAlign=top;align=left;spacingLeft=6;',
        'group3':'rounded=1;arcSize=4;fillColor=#e4e2dd;strokeColor=none;verticalAlign=top;align=left;spacingLeft=6;',
        'group2':'rounded=1;arcSize=4;fillColor=#ffffff;strokeColor=#898781;dashed=1;verticalAlign=top;',
        'box':'rounded=1;arcSize=10;fillColor=#ffffff;strokeColor=#898781;',
        'cyl':'shape=cylinder3;boundedLbl=1;size=10;fillColor=#ffffff;strokeColor=#898781;'}[k]+base
    cells.append(f'<mxCell id="{id}" value="{esc(val)}" style="{st}" vertex="1" parent="1"><mxGeometry x="{x}" y="{y}" width="{w}" height="{h}" as="geometry"/></mxCell>')
for id,s,t,pts,lab,pos in E:
    sv=vid[s];tv=vid[t]
    ex=(pts[0][0]-sv[2])/sv[4]; ey=(pts[0][1]-sv[3])/sv[5]
    nx=(pts[-1][0]-tv[2])/tv[4]; ny=(pts[-1][1]-tv[3])/tv[5]
    st=f'edgeStyle=orthogonalEdgeStyle;rounded=0;html=1;strokeColor=#898781;fontColor=#52514e;fontSize=11;endArrow=block;endFill=1;exitX={ex:.4f};exitY={ey:.4f};exitDx=0;exitDy=0;entryX={nx:.4f};entryY={ny:.4f};entryDx=0;entryDy=0;labelBackgroundColor=#ffffff;'
    val='<br>'.join(lab)
    mids=''.join(f'<mxPoint x="{a}" y="{b}"/>' for a,b in pts[1:-1])
    cells.append(f'<mxCell id="{id}" value="{esc(val)}" style="{st}" edge="1" parent="1" source="{s}" target="{t}"><mxGeometry relative="1" as="geometry">'+(f'<Array as="points">{mids}</Array>' if mids else '')+'</mxGeometry></mxCell>')
mx=f'<mxfile><diagram id="d" name="ジョブの構成"><mxGraphModel dx="{W}" dy="{H}" grid="1" gridSize="10" guides="1" tooltips="1" connect="1" arrows="1" fold="1" page="1" pageScale="1" pageWidth="{W}" pageHeight="{H}" background="#ffffff" math="0" shadow="0"><root>'+''.join(cells)+'</root></mxGraphModel></diagram></mxfile>'
out=f'<svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" version="1.1" width="{W}px" height="{H}px" viewBox="0 0 {W} {H}" content="{esc(mx)}" font-family="Helvetica, Arial, sans-serif">'+'\n'.join(svg)+'</svg>'
import sys; open(sys.argv[1],'w',encoding='utf-8').write(out)
