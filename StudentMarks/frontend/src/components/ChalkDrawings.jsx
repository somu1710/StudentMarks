// Chalk drawings on the blackboard.
// The bottom row changes with the group.
export default function ChalkDrawings({ group }) {
  const isBiology = group === "Maths Biology";
  const isComputer = group === "Computer Maths";

  return (
    <svg
      className="chalk"
      viewBox="0 0 600 330"
      aria-hidden="true"
    >
      <defs>
        {/* Makes the lines rough, like chalk */}
        <filter id="rough">
          <feTurbulence
            type="fractalNoise"
            baseFrequency="0.7"
            numOctaves="2"
            result="noise"
          />
          <feDisplacementMap
            in="SourceGraphic"
            in2="noise"
            scale="3"
          />
        </filter>
      </defs>

      <g filter="url(#rough)">
        <Maths />
        <Science />

        {isBiology && (
          <>
            <Leaf />
            <Dna />
            <Cell />
          </>
        )}

        {isComputer && (
          <>
            <Tree />
            <Code />
            <Gate />
          </>
        )}

        {!group && (
          <>
            <Leaf />
            <Code />
            <Cell />
          </>
        )}
      </g>
    </svg>
  );
}

function Maths() {
  return (
    <>
      <path d="M30 130V40L140 130Z" />
      <path d="M30 116H44V130" />
      <text x="12" y="92">a</text>
      <text x="74" y="154">b</text>
      <text x="94" y="78">c</text>

      <path d="M190 118H330M260 18V142" />
      <path
        className="yellow"
        d="M206 28Q260 208 314 28"
      />
    </>
  );
}

function Science() {
  return (
    <>
      <path
        d="M410 34L450 57V103L410 126
           L370 103V57Z"
      />
      <circle cx="410" cy="80" r="27" />

      <path d="M500 24H580M540 24L574 116" />
      <path
        strokeDasharray="5 7"
        d="M540 30V128"
      />
      <circle
        className="yellow"
        cx="579"
        cy="129"
        r="13"
      />
    </>
  );
}

function Leaf() {
  return (
    <>
      <path
        d="M44 288C56 206 126 188 192 196
           C190 262 128 312 44 288Z"
      />
      <path d="M24 306C78 272 130 236 178 206" />
      <path
        d="M80 270L82 230M112 249L118 210
           M80 270L122 282M112 249L156 254"
      />
    </>
  );
}

function Dna() {
  return (
    <>
      <path
        d="M236 250C258 196 276 196 298 250
           S338 304 360 250S400 196 422 250"
      />
      <path
        className="yellow"
        d="M236 250C258 304 276 304 298 250
           S338 196 360 250S400 304 422 250"
      />
      <path
        d="M254 222V278M267 212V288M280 222V278
           M316 222V278M329 212V288M342 222V278
           M378 222V278M391 212V288M404 222V278"
      />
    </>
  );
}

function Cell() {
  return (
    <>
      <path
        d="M462 246C462 204 498 194 524 200
           C564 206 578 238 566 268
           C552 304 510 306 486 292
           C468 280 462 266 462 246Z"
      />
      <circle
        className="yellow"
        cx="522"
        cy="248"
        r="17"
      />
      <path
        d="M486 226L494 232M490 268L500 264
           M540 278L548 272M546 222L552 228"
      />
    </>
  );
}

function Tree() {
  return (
    <>
      <path
        d="M106 214L78 240M124 214L152 240
           M60 262L48 282M76 264L88 282"
      />
      <circle
        className="yellow"
        cx="115"
        cy="204"
        r="14"
      />
      <circle cx="68" cy="250" r="14" />
      <circle cx="162" cy="250" r="14" />
      <circle cx="42" cy="296" r="14" />
      <circle cx="94" cy="296" r="14" />
    </>
  );
}

function Code() {
  return (
    <>
      <path
        d="M276 198C254 200 266 240 246 250
           C266 260 254 300 276 302"
      />
      <path
        d="M386 198C408 200 396 240 416 250
           C396 260 408 300 386 302"
      />
      <path
        className="yellow"
        d="M296 222H350M312 242H372
           M312 262H346M296 282H334"
      />
    </>
  );
}

function Gate() {
  return (
    <>
      <path
        d="M478 212H508A38 38 0 0 1 508 288
           H478Z"
      />
      <path d="M446 232H478M446 268H478" />
      <path className="yellow" d="M546 250H584" />
    </>
  );
}
