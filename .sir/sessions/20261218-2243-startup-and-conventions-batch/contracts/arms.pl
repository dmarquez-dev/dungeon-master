# BEGIN arms.pl
# ARMS -- switch-expression arm census (contract C2 of 20261218-2243-startup-and-conventions-batch).
# The tokenizer below (from 'my @ops' to the end of 'sub tokens') is copied byte for byte from ctok.pl in
# .sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md (its lines 35-113 once
# extracted): comments, preprocessor lines, and string and char literals (interpolation holes included) are
# single tokens, so a '=>' inside them is never seen.
# An arm's own '=>' is found as ctok.pl's arrow and arms modes find it: the innermost bracket around the '=>'
# is a '{' directly preceded by the keyword 'switch', and it is the first '=>' at that level since the '{' or
# since the last ',' at that level.
# Usage: perl arms.pl census <file>...
#        perl arms.pl census --root <dir> <listfile>   (names in the list are relative to <dir>, printed as listed)
#            prints <file>:<line>: => arm <class> for every arm's own '=>', where <class> is
#              inline  the '=>' is neither the first nor the last code token on its line (value on the '=>' line)
#              lead    the '=>' is the first code token on its line and the value follows it on that line
#              wrapped the '=>' is the last code token on its line (the value starts on a later line)
#            then one line: TOTAL FILES=<n> ARMS=<n> INLINE=<n> LEAD=<n> WRAPPED=<n>
#        perl arms.pl selftest <work-dir>
#            writes fx-arms.cs and fx-arms-wrapped.cs into <work-dir> (an existing directory), runs the census on
#            each, compares with the expectations written in this file, and prints one line per check and then
#            SELFTEST PASS=<n> FAIL=<n>
use strict; use warnings;
my @ops = ('>>>=', '>>=', '<<=', '??=', '...', '=>', '==', '!=', '<=', '>=', '&&', '||', '++', '--',
	'+=', '-=', '*=', '/=', '%=', '&=', '|=', '^=', '??', '?.', '::', '->', '..', '<<');
my $opre = join '|', map { quotemeta } @ops;
my ($s, $line);
sub skip_hole {	# at the char after '{' of an interpolation hole; advance past the matching '}'
	my $depth = 0;
	while (pos($s) < length $s) {
		if ($s =~ /\G[^"'{}\/@\$]+/gc) { next }
		if ($s =~ /\G\{/gc) { $depth++; next }
		if ($s =~ /\G\}/gc) { return if $depth == 0; $depth--; next }
		if (lex_literal()) { next }
		$s =~ /\G./gcs;
	}
	die "unterminated interpolation hole\n";
}
sub lex_literal {	# a string or char literal at pos; returns 1 and advances, or 0
	my $start = pos($s);
	if ($s =~ /\G(\$*)("{3,})/gc) {	# raw
		my $q = $2;
		$s =~ /\G.*?\Q$q\E/gcs or die "unterminated raw string at line $line\n";
		return 1;
	}
	if ($s =~ /\G(?:\$+\@|\@\$+)"/gc) {	# interpolated verbatim
		while (1) {
			if ($s =~ /\G[^"{]+/gc) { next }
			if ($s =~ /\G""/gc || $s =~ /\G\{\{/gc) { next }
			if ($s =~ /\G\{/gc) { skip_hole(); next }
			if ($s =~ /\G"/gc) { return 1 }
			die "unterminated verbatim interpolated string at line $line\n";
		}
	}
	if ($s =~ /\G\@"/gc) {	# verbatim
		$s =~ /\G(?:[^"]|"")*"/gc or die "unterminated verbatim string at line $line\n";
		return 1;
	}
	if ($s =~ /\G\$+"/gc) {	# interpolated
		while (1) {
			if ($s =~ /\G[^"\\{\r\n]+/gc) { next }
			if ($s =~ /\G\\./gcs || $s =~ /\G\{\{/gc) { next }
			if ($s =~ /\G\{/gc) { skip_hole(); next }
			if ($s =~ /\G"/gc) { return 1 }
			die "unterminated interpolated string at line $line\n";
		}
	}
	if ($s =~ /\G"(?:[^"\\\r\n]|\\.)*"/gc) { return 1 }
	if ($s =~ /\G'(?:[^'\\\r\n]|\\.)+'/gc) { return 1 }
	pos($s) = $start;
	return 0;
}
sub tokens {	# returns list of [line, text]
	my ($file) = @_;
	open my $fh, '<:raw', $file or die "$file: $!";
	local $/;
	$s = <$fh>;
	close $fh;
	$s =~ s/\A\xEF\xBB\xBF//;
	$line = 1;
	my @t;
	my $bol = 1;
	pos($s) = 0;
	while (pos($s) < length $s) {
		if ($s =~ /\G([ \t\r\n\f\x0B]+)/gc) { my $w = $1; my $n = ($w =~ tr/\n//); $line += $n; $bol = 1 if $n; next }
		my $start = pos($s);
		my $tline = $line;
		if ($bol && $s =~ /\G#[^\r\n]*/gc) { }
		elsif ($s =~ /\G\/\/[^\r\n]*/gc) { }
		elsif ($s =~ /\G\/\*.*?\*\//gcs) { }
		elsif (lex_literal()) { }
		elsif ($s =~ /\G\@?[A-Za-z_][A-Za-z0-9_]*/gc) { }
		elsif ($s =~ /\G[0-9][0-9A-Za-z_]*(?:\.[0-9][0-9A-Za-z_]*)?/gc) { }
		elsif ($s =~ /\G(?:$opre)/gc) { }
		else { $s =~ /\G./gcs }
		my $text = substr($s, $start, pos($s) - $start);
		$line += ($text =~ tr/\n//);
		$bol = 0;
		push @t, [$tline, $text];
	}
	return @t;
}
sub census {	# census over [path, shown name] pairs; returns the output lines, TOTAL last
	my @pairs = @_;
	my @out;
	my ($n, $inline, $lead, $wrapped) = (0, 0, 0, 0);
	for my $pair (@pairs) {
		my ($file, $show) = @$pair;
		my @tk = grep { $_->[1] !~ m{^(?://|/\*|#)} } tokens($file);	# code tokens only
		my (%first, %last, @par, @stack, %arm);
		for my $j (reverse 0 .. $#tk) { $first{$tk[$j][0]} = $j }
		for my $j (0 .. $#tk) { $last{$tk[$j][0]} = $j }
		for my $j (0 .. $#tk) {	# innermost enclosing opener of every token
			my $y = $tk[$j][1];
			$par[$j] = @stack ? $stack[-1] : -1;
			if ($y eq '(' || $y eq '[' || $y eq '{') { push @stack, $j }
			elsif ($y eq ')' || $y eq ']' || $y eq '}') { pop @stack }
		}
		for my $j (0 .. $#tk) {
			my $y = $tk[$j][1];
			my $o = $par[$j];
			if ($y eq ',' && $o >= 0) { delete $arm{$o}; next }	# a new arm starts after a ',' at the arm level
			next unless $y eq '=>';
			next unless $o > 0 && $tk[$o][1] eq '{' && $tk[$o - 1][1] eq 'switch';
			next if $arm{$o};	# a later '=>' in the same arm belongs to its value
			$arm{$o} = 1;
			my $l = $tk[$j][0];
			my $class = $last{$l} == $j ? 'wrapped' : $first{$l} == $j ? 'lead' : 'inline';
			$n++;
			if ($class eq 'inline') { $inline++ } elsif ($class eq 'lead') { $lead++ } else { $wrapped++ }
			push @out, sprintf('%s:%d: => arm %s', $show, $l, $class);
		}
	}
	push @out, sprintf('TOTAL FILES=%d ARMS=%d INLINE=%d LEAD=%d WRAPPED=%d', scalar @pairs, $n, $inline, $lead, $wrapped);
	return @out;
}
my @fixture = (
	"class C\r\n", "{\r\n", "\tint S(int k) => k switch\r\n", "\t{\r\n", "\t\t1 => 2,\r\n", "\t\t2 or 3 => 4,\r\n",
	"\t\t(5, 6) => 7,\r\n", "\t\t{ Length: 8 } => 9,\r\n", "\t\t[10, 11] => 12,\r\n", "\t\tint n when n > 13 => 14,\r\n",
	"\t\t15 =>\r\n", "\t\t\t16,\r\n", "\t\t17\r\n", "\t\t\t=> 18,\r\n", "\t\t_ => k switch { 19 => 20, _ => 21 },\r\n",
	"\t};\r\n", "\tstring T(int k) => k switch { 1 => \"a => b\", _ => F(x => x) };\r\n", "\tvoid U(int k)\r\n", "\t{\r\n",
	"\t\tswitch (k) { case 1: break; }\r\n", "\t\t// 1 => 2\r\n", "\t\tvar s = \"c => d\";\r\n",
	"\t\tFunc<int, int> f = x => x switch { 0 => 0, _ => 1 };\r\n",
	"\t\tvar v = \$\"{k switch { 1 => \"one\", _ => \"many\" }}\";\r\n", "\t}\r\n", "}\r\n");
my @expected = (
	'fx-arms.cs:5: => arm inline', 'fx-arms.cs:6: => arm inline', 'fx-arms.cs:7: => arm inline',
	'fx-arms.cs:8: => arm inline', 'fx-arms.cs:9: => arm inline', 'fx-arms.cs:10: => arm inline',
	'fx-arms.cs:11: => arm wrapped', 'fx-arms.cs:14: => arm lead', 'fx-arms.cs:15: => arm inline',
	'fx-arms.cs:15: => arm inline', 'fx-arms.cs:15: => arm inline', 'fx-arms.cs:17: => arm inline',
	'fx-arms.cs:17: => arm inline', 'fx-arms.cs:23: => arm inline', 'fx-arms.cs:23: => arm inline',
	'TOTAL FILES=1 ARMS=15 INLINE=13 LEAD=1 WRAPPED=1');
my $mode = shift @ARGV // '';
if ($mode eq 'census') {
	my @pairs;
	if (@ARGV >= 3 && $ARGV[0] eq q{--root}) {
		my ($root, $list) = @ARGV[1, 2];
		open my $lh, q{<}, $list or die "$list: $!";
		while (my $r = <$lh>) { $r =~ s/\s+\z//; next if $r eq q{}; push @pairs, ["$root/$r", $r] }
		close $lh;
	}
	else { @pairs = map { [$_, $_] } @ARGV }
	print "$_\n" for census(@pairs);
}
elsif ($mode eq 'selftest') {
	my $work = shift @ARGV;
	die "usage: perl arms.pl selftest <work-dir>\n" unless defined $work && -d $work;
	my ($pass, $fail) = (0, 0);
	my $check = sub { my ($name, $ok) = @_; printf "CHECK %s %s\n", $name, $ok ? 'PASS' : 'FAIL'; $ok ? $pass++ : $fail++ };
	my $put = sub { my ($name, @lines) = @_; open my $o, '>:raw', "$work/$name" or die "$work/$name: $!"; print $o join('', @lines); close $o; return "$work/$name" };
	my $base = $put->('fx-arms.cs', @fixture);
	my @got = census([$base, 'fx-arms.cs']);
	$check->('FIXTURE-LINES', join("\n", @got) eq join("\n", @expected));
	# Must-differ control: the same fixture with arm '1 => 2,' (line 5) wrapped after its '=>'. The census
	# has to see one more wrapped arm and one fewer inline arm, with the arm count unchanged.
	my @variant = @fixture;
	splice @variant, 4, 1, "\t\t1 =>\r\n", "\t\t\t2,\r\n";
	my $wrapped = $put->('fx-arms-wrapped.cs', @variant);
	my @vgot = census([$wrapped, 'fx-arms-wrapped.cs']);
	$check->('CONTROL-WRAPPED-ARM', $vgot[-1] eq 'TOTAL FILES=1 ARMS=15 INLINE=12 LEAD=1 WRAPPED=2' && $vgot[0] eq 'fx-arms-wrapped.cs:5: => arm wrapped');
	$check->('CONTROL-DIFFERS-FROM-BASE', $vgot[-1] ne $got[-1]);
	print "SELFTEST PASS=$pass FAIL=$fail\n";
}
else { die "usage: perl arms.pl census [--root <dir> <listfile> | <file>...] | selftest <work-dir>\n" }
# END arms.pl
