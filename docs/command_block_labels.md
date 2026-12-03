# Command Block Interactive Labels – Tremont IL

Place these near the corresponding landmark after running `/function tremont/init`.

**How to use in-game:**
1. `/give @s command_block`
2. Place the command block at the listed coordinates (Y ≈ -59 or just above ground)
3. Set to **Impulse**, **Unconditional**, **Needs Redstone**
4. Paste the `tellraw` command
5. Put a pressure plate or button on/next to it

Players within ~8 blocks will see the name.

---

### Tremont High School
- Approx: `862 -59 1178`
```
tellraw @a[r=8] {"rawtext":[{"text":"§eTremont High School"}]}
```

### Tremont Elementary School
- Approx: `1116 -59 900`
```
tellraw @a[r=8] {"rawtext":[{"text":"§eTremont Elementary School"}]}
```

### Tremont Junior High School
- Nearby High School area (West Pearl St)
```
tellraw @a[r=8] {"rawtext":[{"text":"§eTremont Junior High School"}]}
```

### United Methodist Church
```
tellraw @a[r=8] {"rawtext":[{"text":"§dTremont United Methodist Church"}]}
```

### Baptist Church
```
tellraw @a[r=8] {"rawtext":[{"text":"§dTremont Baptist Church"}]}
```

### Apostolic Christian Church
```
tellraw @a[r=8] {"rawtext":[{"text":"§dApostolic Christian Church"}]}
```

### Public Library
```
tellraw @a[r=8] {"rawtext":[{"text":"§bTremont District Public Library"}]}
```

### Post Office
```
tellraw @a[r=8] {"rawtext":[{"text":"§6Tremont Post Office"}]}
```

### Fire Department
```
tellraw @a[r=8] {"rawtext":[{"text":"§cTremont Fire Department"}]}
```

### Cullinan Park / City Park
```
tellraw @a[r=8] {"rawtext":[{"text":"§aCullinan Park / Tremont City Park"}]}
```

### Perdue's Grill
- 201 S Sampson St area
```
tellraw @a[r=8] {"rawtext":[{"text":"§ePerdue's Grill"}]}
```

### Jack's Cafe
- 130 Lake St area
```
tellraw @a[r=8] {"rawtext":[{"text":"§eJack's Cafe"}]}
```

### Beecham's Market
```
tellraw @a[r=8] {"rawtext":[{"text":"§aBeecham's Market"}]}
```

### Casey's
```
tellraw @a[r=8] {"rawtext":[{"text":"§cCasey's"}]}
```

### Tremont Gallery
- 109 W Pearl St
```
tellraw @a[r=8] {"rawtext":[{"text":"§dTremont Gallery"}]}
```

Coordinates are approximate centroids from the generation transform. Adjust a few blocks if needed after the world builds.
